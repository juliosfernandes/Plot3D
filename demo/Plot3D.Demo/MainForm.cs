using System;
using System.Windows.Forms;
using Plot3D.Colormaps;
using Plot3D.WinForms;

namespace Plot3D.Demo
{
    public class MainForm : Form
    {
        private readonly FormsPlot3D formsPlot;
        private readonly ToolStripStatusLabel statusLabel;

        public MainForm()
        {
            Text = "Plot3D demo";
            Width = 1200;
            Height = 850;

            formsPlot = new FormsPlot3D { Dock = DockStyle.Fill };
            var status = new StatusStrip();
            statusLabel = new ToolStripStatusLabel(
                "Esq: girar | Dir ou Shift+Esq: pan | Roda/meio: zoom | Duplo clique ou A: autoscale | F: autozoom | " +
                "R: reset | 0-3: vistas | P: orto/persp | Clique: selecionar (Ctrl = adicionar) | Esc: limpar");
            status.Items.Add(statusLabel);

            Controls.Add(formsPlot);
            Controls.Add(status);

            BuildPlot(formsPlot.Plot);
            formsPlot.Plot.SelectionChanged += OnSelectionChanged;
        }

        private static void BuildPlot(Plot plot)
        {
            // sinc surface
            var surface = plot.Add.Function((x, y) =>
            {
                double r = Math.Sqrt(x * x + y * y);
                return r < 1e-9 ? 1.0 : Math.Sin(r) / r;
            }, -10, 10, -10, 10, 80, 80);
            surface.Colormap = new Viridis();
            surface.ShowWireframe = true;
            surface.LegendText = "sin(r)/r";

            // helix colored by height
            int n = 400;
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
            helix.MarkerSize = 5;
            helix.LineWidth = 2;
            helix.LegendText = "Hélice";

            plot.Axes.SetLabels("X [m]", "Y [m]", "Z [-]");
            plot.Legend.IsVisible = true;
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            statusLabel.Text = e.Hit == null ? "Nada selecionado" : "Selecionado: " + e.Hit;
        }
    }
}
