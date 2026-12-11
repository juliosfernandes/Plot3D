using System;
using System.Linq;
using System.Windows.Forms;
using Plot3D.Colormaps;
using Plot3D.Examples;
using Plot3D.Plottables;
using Plot3D.Skia;
using Plot3D.WinForms;

namespace Plot3D.Demo
{
    public class MainForm : Form
    {
        private readonly ControlPlot3D controlPlot;
        private readonly ToolStripStatusLabel statusLabel;
        private readonly TreeView recipes = new TreeView { Dock = DockStyle.Fill, HideSelection = false };
        private readonly PlotInspectorPanel inspector = new PlotInspectorPanel { Dock = DockStyle.Fill };

        public MainForm()
        {
            Text = "Plot3D demo";
            Width = 1500;
            Height = 900;

            controlPlot = new ControlPlot3D { Dock = DockStyle.Fill };

            var menu = new MenuStrip();
            var export = new ToolStripMenuItem("Export");
            export.DropDownItems.Add("SVG (vector, no dependencies)...", null, (s, e) => Export("SVG|*.svg", p => controlPlot.Plot.SaveSvg(p, ClientSize.Width, ClientSize.Height)));
            export.DropDownItems.Add("PNG (Skia)...", null, (s, e) => Export("PNG|*.png", p => controlPlot.Plot.SavePng(p, ClientSize.Width, ClientSize.Height)));
            export.DropDownItems.Add("PDF (Skia)...", null, (s, e) => Export("PDF|*.pdf", p => controlPlot.Plot.SavePdf(p, ClientSize.Width, ClientSize.Height)));
            menu.Items.Add(export);

            // every cookbook recipe (the same code shown in docs/cookbook), grouped by category
            var examples = new ToolStripMenuItem("Examples");
            examples.DropDownItems.Add("Interactive demo (hover, selection, transparency)", null, (s, e) => Load(CreateInteractiveDemo(), "Interactive demo"));
            examples.DropDownItems.Add("Animation player (aircraft flight)...", null, (s, e) => ShowPlayer());
            examples.DropDownItems.Add(new ToolStripSeparator());
            foreach (var category in Cookbook.Categories)
            {
                var item = new ToolStripMenuItem(category.Title) { ToolTipText = category.Description };
                foreach (var recipe in Cookbook.All)
                {
                    if (recipe.Category != category) continue;
                    var r = recipe;
                    item.DropDownItems.Add(new ToolStripMenuItem(r.Title, null, (s, e) => Load(r.CreatePlot(), r.ToString())) { ToolTipText = r.Description });
                }
                examples.DropDownItems.Add(item);
            }
            menu.Items.Add(examples);

            var status = new StatusStrip();
            statusLabel = new ToolStripStatusLabel(
                "Right: rotate | Middle: pan | Wheel: zoom at cursor | A: autoscale | F: autozoom | " +
                "R: reset | 0-3: views | P: ortho/persp | Esc: clear selection");
            status.Items.Add(statusLabel);

            // left: every cookbook recipe; center: the plot; right: element tree + property grid
            var interactive = new TreeNode("Interactive demo (hover, selection, transparency)");
            recipes.Nodes.Add(interactive);
            foreach (var category in Cookbook.Categories)
            {
                var node = new TreeNode(category.Title) { ToolTipText = category.Description };
                foreach (var recipe in Cookbook.All)
                    if (recipe.Category == category) node.Nodes.Add(new TreeNode(recipe.Title) { Tag = recipe, ToolTipText = recipe.Description });
                recipes.Nodes.Add(node);
            }
            recipes.ShowNodeToolTips = true;
            recipes.AfterSelect += (s, e) =>
            {
                var recipe = e.Node.Tag as Recipe;
                if (recipe != null) Load(recipe.CreatePlot(), recipe.ToString());
                else if (e.Node == interactive) Load(CreateInteractiveDemo(), "Interactive demo");
            };
            inspector.Changed += (s, edited) =>
            {
                if (edited is ExpressionSurface3D) controlPlot.Plot.Axes.AutoScale();   // a new function has another range
                controlPlot.Refresh();
            };

            var right = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel2 };
            right.Panel1.Controls.Add(controlPlot);
            right.Panel2.Controls.Add(inspector);
            var main = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
            main.Panel1.Controls.Add(recipes);
            main.Panel2.Controls.Add(right);

            Controls.Add(main);
            Controls.Add(status);
            Controls.Add(menu);
            MainMenuStrip = menu;
            Shown += (s, e) =>
            {
                main.SplitterDistance = 280;
                right.SplitterDistance = Math.Max(300, right.Width - 360);
            };

            Load(CreateInteractiveDemo(), "Interactive demo");
        }

        /// <summary>Shows a new plot in the control (input state is reset) and hooks the status bar to it.</summary>
        private void Load(Plot plot, string title)
        {
            controlPlot.Reset(plot);
            Plot3D.Examples.Recipes.RecipeInteractions.Apply(plot, controlPlot.UserInputProcessor);   // recipes that drag data
            inspector.Plot = plot;
            plot.SelectionChanged += OnSelectionChanged;
            plot.HoverChanged += (s, e) => statusLabel.Text = e.Current == null ? "" : "Under the mouse: " + e.Current;
            Text = "Plot3D demo — " + title;
            controlPlot.Invalidate();
        }

        private static Plot CreateInteractiveDemo()
        {
            var plot = new Plot();
            // sinc surface with node markers (marker size is in screen pixels)
            var surface = plot.Add.Function((x, y) =>
            {
                double r = Math.Sqrt(x * x + y * y);
                return r < 1e-9 ? 1.0 : Math.Sin(r) / r;
            }, -10, 10, -10, 10, 60, 60);
            surface.Colormap = new Viridis();
            surface.ShowEdges = true;
            surface.EdgeLineStyle.Color = new Color(0, 0, 0, 120);
            surface.ShowMarkers(MarkerShape.FilledCircle, 4);
            surface.MarkerEvery = 3;
            surface.LegendText = "sin(r)/r";
            surface.IsHighlightEnabled = true;                    // hover: ring on the node under the cursor

            // translucent paraboloid to exercise transparency sorting
            var bowl = plot.Add.Function((x, y) => 0.006 * (x * x + y * y) - 0.4, -10, 10, -10, 10, 40, 40);
            bowl.SolidColor = new Color(214, 39, 40);
            bowl.Opacity = 0.35f;
            bowl.LegendText = "Paraboloid (35%)";
            bowl.IsHighlightEnabled = true;
            bowl.HighlightTarget = HighlightTarget.Plottable;    // hover: whole surface (edges lit)

            // helix colored by height, with open-diamond markers
            int n = 300;
            var xs = new double[n];
            var ys = new double[n];
            var zs = new double[n];
            for (int i = 0; i < n; i++)
            {
                double t = i * 6 * Math.PI / (n - 1);
                xs[i] = 8 * Math.Cos(t);
                ys[i] = 8 * Math.Sin(t);
                zs[i] = -0.3 + 1.3 * i / (n - 1);
            }
            var helix = plot.Add.Scatter(xs, ys, zs);
            helix.Colormap = new Jet();
            helix.MarkerShape = MarkerShape.OpenDiamond;
            helix.MarkerSize = 9;
            helix.LineWidth = 2;
            helix.LegendText = "Helix";
            helix.IsHighlightEnabled = true;
            helix.HighlightTarget = HighlightTarget.Plottable;   // hover: whole line

            plot.Axes.SetLabels("X [m]", "Y [m]", "Z [-]");
            plot.Legend.IsVisible = true;
            // the left button has no default action: this demo uses it to select (Ctrl adds to the selection)
            Plot3D.Examples.Recipes.RecipeInteractions.Add(plot, new Plot3D.Interactivity.UserActionResponses.SingleClickSelect(Plot3D.Interactivity.StandardMouseButtons.Left));
            return plot;
        }

        /// <summary>A window with the video-like player: an aircraft flying a climbing turn.</summary>
        private void ShowPlayer()
        {
            var form = new Form { Text = "Plot3D animation player", Width = 1100, Height = 750, StartPosition = FormStartPosition.CenterParent };
            var player = new PlayerPlot3D { Dock = DockStyle.Fill };
            form.Controls.Add(player);
            form.Shown += (s, e) =>
            {
                Plot3D.Animations.Animation animation = Plot3D.Examples.SampleAnimations.AircraftFlight(player.Plot);
                player.Load(animation);

                // YouTube-like settings: the gear opens a menu configured here
                var overlay = player.Overlay;
                overlay.ShowSettings = true;
                overlay.ShowSpeed = false;
                overlay.SettingsMenu.Add(Plot3D.Animations.PlayerMenuItems.Speed(overlay, new double[] { 0.25, 0.5, 1, 2, 4, 8, 16 }));
                overlay.SettingsMenu.Add(Plot3D.Animations.PlayerMenuItems.Loop(player.Player));
                var path = player.Plot.PlottableList.OfType<Plot3D.Plottables.Scatter3D>().First();
                overlay.SettingsMenu.Add(new Plot3D.Animations.MenuToggle("Show trajectory", () => path.IsVisible, v => path.IsVisible = v));
                overlay.SettingsMenu.Add(new Plot3D.Animations.MenuSeparator());
                overlay.SettingsMenu.Add(Plot3D.Animations.PlayerMenuItems.Export(overlay, "Export video…"));
                overlay.SettingsMenu.Add(new Plot3D.Animations.MenuAction("Reset camera", player.Player.ResetCameraOffset));
                player.Play();
            };
            form.Show(this);
        }

        private void Export(string filter, Action<string> save)
        {
            using (var dialog = new SaveFileDialog { Filter = filter })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    save(dialog.FileName);
                    statusLabel.Text = "Saved: " + dialog.FileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            controlPlot.Invalidate();
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            statusLabel.Text = e.Hit == null ? "Nothing selected" : "Selected: " + e.Hit;
        }
    }
}
