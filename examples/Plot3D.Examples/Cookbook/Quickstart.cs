using System;
using Plot3D.Colormaps;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(1, "quickstart", "Primeiros passos", "Os plots mais simples: uma superfície, uma linha, uma nuvem de pontos e várias coisas juntas.")]
    public static class Quickstart
    {
        [Recipe("Superfície a partir de uma função", "plot.Add.Function amostra z = f(x, y) numa grade regular e colore pela altura.")]
        public static void SurfaceFromFunction(Plot plot)
        {
            plot.Add.Function(SampleData.Sinc, -10, 10, -10, 10, 60, 60);
        }

        [Recipe("Linha 3D", "plot.Add.ScatterLine liga os pontos na ordem dada.", Svg = true)]
        public static void Line(Plot plot)
        {
            int n = 400;
            var xs = new double[n];
            var ys = new double[n];
            var zs = new double[n];
            for (int i = 0; i < n; i++)
            {
                double t = i * 6 * Math.PI / (n - 1);
                xs[i] = Math.Cos(t);
                ys[i] = Math.Sin(t);
                zs[i] = t / (2 * Math.PI);
            }
            var helix = plot.Add.ScatterLine(xs, ys, zs);
            helix.LineWidth = 2;
        }

        [Recipe("Nuvem de pontos", "plot.Add.ScatterPoints desenha só marcadores; o tamanho é em pixels de tela.", Svg = true)]
        public static void PointCloud(Plot plot)
        {
            var random = new Random(0);
            double[] xs = SampleData.RandomNormal(random, 500);
            double[] ys = SampleData.RandomNormal(random, 500);
            double[] zs = SampleData.RandomNormal(random, 500);
            var cloud = plot.Add.ScatterPoints(xs, ys, zs);
            cloud.MarkerSize = 5;
        }

        [Recipe("Vários plottables, rótulos e legenda", "Cada plot.Add.* cria um plottable; a legenda lista os que têm LegendText.")]
        public static void Combined(Plot plot)
        {
            var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3, 40, 40);
            surface.Colormap = new Viridis();
            surface.LegendText = "sin(x)·cos(y)";

            var xs = new double[100];
            var ys = new double[100];
            var zs = new double[100];
            for (int i = 0; i < 100; i++)
            {
                xs[i] = -3 + 6.0 * i / 99;
                ys[i] = 0;
                zs[i] = Math.Sin(xs[i]) + 0.05;
            }
            var cut = plot.Add.ScatterLine(xs, ys, zs, Colors.Red);
            cut.LineWidth = 3;
            cut.LegendText = "Corte y = 0";

            plot.Axes.SetLabels("x", "y", "z");
            plot.Title("Superfície e corte");
            plot.Legend.IsVisible = true;
        }
    }
}
