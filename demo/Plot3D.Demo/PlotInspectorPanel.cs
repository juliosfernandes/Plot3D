using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Plot3D.Plottables;
using SD = System.Drawing;

namespace Plot3D.Demo
{
    /// <summary>
    /// Element tree of a plot (plottables, axes, grids, camera, lighting, legend...) built by reflection, and the
    /// WinForms PropertyGrid for the selected item, like the inspector of the web demo. Edits call Invalidate() on the
    /// item and the items above it (cached geometry is rebuilt) and raise <see cref="Changed"/>.
    /// </summary>
    public class PlotInspectorPanel : UserControl
    {
        private readonly TreeView tree = new TreeView { Dock = DockStyle.Fill, HideSelection = false };
        private readonly PropertyGrid grid = new PropertyGrid { Dock = DockStyle.Fill, ToolbarVisible = false, PropertySort = PropertySort.Alphabetical };
        private Plot plot;

        /// <summary>Raised after a property changed, with the edited object.</summary>
        public event EventHandler<object> Changed;

        static PlotInspectorPanel()
        {
            // editors for the library's own types, registered here so the core stays free of WinForms
            TypeDescriptor.AddAttributes(typeof(Color), new TypeConverterAttribute(typeof(PlotColorConverter)), new EditorAttribute(typeof(PlotColorEditor), typeof(UITypeEditor)));
            TypeDescriptor.AddAttributes(typeof(IColormap), new TypeConverterAttribute(typeof(ImplementationConverter)));
        }

        public PlotInspectorPanel()
        {
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };
            split.Panel1.Controls.Add(tree);
            split.Panel2.Controls.Add(grid);
            Controls.Add(split);
            tree.AfterSelect += (s, e) => grid.SelectedObject = e.Node.Tag;
            grid.PropertyValueChanged += OnPropertyValueChanged;
        }

        public Plot Plot
        {
            get { return plot; }
            set { plot = value; Rebuild(); }
        }

        public void Rebuild()
        {
            tree.BeginUpdate();
            tree.Nodes.Clear();
            if (plot != null)
            {
                var visited = new HashSet<object>(new ReferenceComparer()) { plot };
                var root = new TreeNode("Gráfico") { Tag = plot };
                var plottables = new TreeNode("Plottables (" + plot.PlottableList.Count + ")");
                root.Nodes.Add(plottables);
                foreach (var p in plot.PlottableList)
                {
                    visited.Add(p);
                    var n = new TreeNode(PlottableLabel(p)) { Tag = p };
                    plottables.Nodes.Add(n);
                    AddChildren(n, visited, 1);
                }
                AddTop(root, "Eixos", plot.Axes, visited);
                AddTop(root, "Câmera", plot.Camera, visited);
                AddTop(root, "Iluminação", plot.Lighting, visited);
                AddTop(root, "Legenda", plot.Legend, visited);
                tree.Nodes.Add(root);
                root.Expand();
                plottables.Expand();
                tree.SelectedNode = plottables.Nodes.Count > 0 ? plottables.Nodes[0] : root;
            }
            tree.EndUpdate();
        }

        private void AddTop(TreeNode root, string label, object value, HashSet<object> visited)
        {
            if (value == null || !visited.Add(value)) return;
            var n = new TreeNode(label) { Tag = value };
            root.Nodes.Add(n);
            AddChildren(n, visited, 1);
        }

        private static string PlottableLabel(object p)
        {
            var legend = p.GetType().GetProperty("LegendText");
            string text = legend == null ? null : legend.GetValue(p) as string;
            return string.IsNullOrWhiteSpace(text) ? p.GetType().Name : text + " (" + p.GetType().Name + ")";
        }

        private static readonly HashSet<string> Skipped = new HashSet<string>
        {
            "Plot3D.Plot", "Plot3D.RenderManager", "Plot3D.PlottableAdder", "Plot3D.SceneTransform", "Plot3D.HitTestResult", "Plot3D.Rendering.MeshData",
        };

        private static bool IsModelType(Type t)
        {
            return t != null && t.Namespace != null && t.Namespace.StartsWith("Plot3D") && !Skipped.Contains(t.FullName);
        }

        private static void AddChildren(TreeNode node, HashSet<object> visited, int depth)
        {
            if (depth > 4 || node.Tag == null) return;
            foreach (var prop in node.Tag.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (prop.GetIndexParameters().Length > 0 || !prop.CanRead) continue;
                Type t = prop.PropertyType;
                if (t.IsValueType || t == typeof(string) || typeof(Delegate).IsAssignableFrom(t)) continue;
                object value;
                try { value = prop.GetValue(node.Tag); } catch { continue; }
                if (value == null) continue;
                var list = value as IEnumerable;
                if (list != null)
                {
                    var items = list.Cast<object>().Where(o => o != null && !o.GetType().IsValueType && IsModelType(o.GetType())).ToList();
                    if (items.Count == 0) continue;
                    var group = new TreeNode(prop.Name + " (" + items.Count + ")");
                    foreach (var item in items)
                    {
                        if (!visited.Add(item)) continue;
                        var child = new TreeNode(item.GetType().Name) { Tag = item };
                        group.Nodes.Add(child);
                        AddChildren(child, visited, depth + 1);
                    }
                    if (group.Nodes.Count > 0) node.Nodes.Add(group);
                    continue;
                }
                if (!IsModelType(value.GetType()) || !visited.Add(value)) continue;
                if (prop.CanWrite && prop.GetSetMethod() != null && (t.IsInterface || t.IsAbstract)) continue;   // edited in the grid
                var n = new TreeNode(prop.Name) { Tag = value };
                node.Nodes.Add(n);
                AddChildren(n, visited, depth + 1);
            }
        }

        private void OnPropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            var node = tree.SelectedNode;
            for (var n = node; n != null; n = n.Parent)
            {
                if (n.Tag == null) continue;
                var invalidate = n.Tag.GetType().GetMethod("Invalidate", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                try { if (invalidate != null) invalidate.Invoke(n.Tag, null); } catch { }
            }
            if (node != null && node.Parent != null && node.Parent.Text.StartsWith("Plottables")) node.Text = PlottableLabel(node.Tag);
            var handler = Changed;
            if (handler != null) handler(this, node == null ? null : node.Tag);
        }

        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            public new bool Equals(object a, object b) { return ReferenceEquals(a, b); }
            public int GetHashCode(object o) { return RuntimeHelpers.GetHashCode(o); }
        }
    }

    /// <summary>Plot3D.Color as "#RRGGBBAA" text in the PropertyGrid.</summary>
    public class PlotColorConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType); }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            var text = value as string;
            return text != null ? Color.FromHex(text.Trim()) : base.ConvertFrom(context, culture, value);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string) && value is Color)
            {
                var c = (Color)value;
                return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2") + (c.A == 255 ? "" : c.A.ToString("X2"));
            }
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }

    /// <summary>Color dialog for Plot3D.Color (keeps the alpha), with a swatch in the grid.</summary>
    public class PlotColorEditor : UITypeEditor
    {
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context) { return UITypeEditorEditStyle.Modal; }

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            Color c = value is Color ? (Color)value : Colors.Black;
            using (var dialog = new ColorDialog { Color = SD.Color.FromArgb(c.R, c.G, c.B), FullOpen = true })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return value;
                return new Color(dialog.Color.R, dialog.Color.G, dialog.Color.B, c.A);
            }
        }

        public override bool GetPaintValueSupported(ITypeDescriptorContext context) { return true; }

        public override void PaintValue(PaintValueEventArgs e)
        {
            if (!(e.Value is Color)) return;
            var c = (Color)e.Value;
            using (var brush = new SD.SolidBrush(SD.Color.FromArgb(c.R, c.G, c.B)))
                e.Graphics.FillRectangle(brush, e.Bounds);
        }
    }

    /// <summary>Drop-down of the concrete types of an interface property (e.g. the colormaps).</summary>
    public class ImplementationConverter : TypeConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { return true; }
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { return true; }

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            Type t = context != null && context.PropertyDescriptor != null ? context.PropertyDescriptor.PropertyType : typeof(IColormap);
            var values = Implementations(t).Select(x => Activator.CreateInstance(x)).ToList();
            return new StandardValuesCollection(values);
        }

        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { return sourceType == typeof(string); }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            Type t = context != null && context.PropertyDescriptor != null ? context.PropertyDescriptor.PropertyType : typeof(IColormap);
            var match = Implementations(t).FirstOrDefault(x => x.Name == value as string);
            return match != null ? Activator.CreateInstance(match) : null;
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string)) return value == null ? "(nenhum)" : value.GetType().Name;
            return base.ConvertTo(context, culture, value, destinationType);
        }

        private static IEnumerable<Type> Implementations(Type t)
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name.StartsWith("Plot3D"))
                .SelectMany(a => { try { return a.GetTypes(); } catch { return new Type[0]; } })
                .Where(x => x.IsPublic && !x.IsAbstract && t.IsAssignableFrom(x) && x.GetConstructor(Type.EmptyTypes) != null)
                .OrderBy(x => x.Name);
        }
    }
}
