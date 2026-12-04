using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Plot3D.Colormaps;

namespace Plot3D.RenderTests
{
    /// <summary>
    /// Renders sample plots to SVG without any GPU (software backend) and checks the output.
    /// Usage: Plot3D.RenderTests.exe [outputFolder]. Exit code 0 = all checks passed.
    /// </summary>
    internal static class Program
    {
        private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
        private static int failures;

        private static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : "output";
            Directory.CreateDirectory(outDir);

            Run(outDir, "surface", SurfacePlot());
            Run(outDir, "surface_xy_view", SurfaceTopView());
            Run(outDir, "surface_transparent_scatter", TransparentAndScatter());

            Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : failures + " CHECK(S) FAILED");
            return failures == 0 ? 0 : 1;
        }

        private static Plot SurfacePlot()
        {
            var plot = new Plot();
            var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3, 40, 40);
            surface.Colormap = new Viridis();
            surface.ShowWireframe = true;
            surface.ShowMarkers(MarkerShape.FilledCircle, 4);
            surface.MarkerEvery = 4;
            surface.LegendText = "sin(x)·cos(y)";
            plot.Axes.SetLabels("X", "Y", "Z");
            plot.Legend.IsVisible = true;
            return plot;
        }

        private static Plot SurfaceTopView()
        {
            Plot plot = SurfacePlot();
            plot.SetView(ViewPreset.XY);
            return plot;
        }

        private static Plot TransparentAndScatter()
        {
            var plot = new Plot();
            var bowl = plot.Add.Function((x, y) => 0.05 * (x * x + y * y), -4, 4, -4, 4, 30, 30);
            bowl.SolidColor = new Color(214, 39, 40);
            bowl.Opacity = 0.4f;
            bowl.LegendText = "Paraboloide 40%";

            int n = 120;
            var xs = new double[n];
            var ys = new double[n];
            var zs = new double[n];
            for (int i = 0; i < n; i++)
            {
                double t = i * 4 * Math.PI / (n - 1);
                xs[i] = 3 * Math.Cos(t);
                ys[i] = 3 * Math.Sin(t);
                zs[i] = 1.6 * i / (n - 1);
            }
            var helix = plot.Add.Scatter(xs, ys, zs);
            helix.Colormap = new Jet();
            helix.MarkerShape = MarkerShape.OpenDiamond;
            helix.MarkerSize = 8;
            helix.LegendText = "Hélice";
            plot.Legend.IsVisible = true;
            return plot;
        }

        private static void Run(string outDir, string name, Plot plot)
        {
            string path = Path.Combine(outDir, name + ".svg");
            try
            {
                plot.SaveSvg(path, 900, 700);
                XDocument doc = XDocument.Load(path);

                int polygons = doc.Descendants(Svg + "polygon").Count();
                int lines = doc.Descendants(Svg + "line").Count();
                var texts = new HashSet<string>(doc.Descendants(Svg + "text").Select(t => t.Value));

                Console.WriteLine("{0}: {1} polygons, {2} lines, {3} texts -> {4}", name, polygons, lines, texts.Count, path);
                Check(name, "has triangles", polygons > 100);
                Check(name, "has grid/axis lines", lines > 10);
                Check(name, "has tick labels", texts.Count > 5);
                Check(name, "has legend text", texts.Any(t => t.Contains("·") || t.Contains("%") || t.Contains("Hélice")));
                Check(name, "no NaN coordinates", !File.ReadAllText(path).Contains("NaN"));
            }
            catch (Exception ex)
            {
                failures++;
                Console.WriteLine("{0}: EXCEPTION {1}", name, ex);
            }
        }

        private static void Check(string name, string what, bool ok)
        {
            if (ok) return;
            failures++;
            Console.WriteLine("  FAIL [{0}] {1}", name, what);
        }
    }
}
