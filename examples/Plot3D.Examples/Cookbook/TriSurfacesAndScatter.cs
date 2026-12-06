using System;
using Plot3D.Colormaps;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(4, "trisurface", "Malhas de triângulos", "TriSurface3D: pontos irregulares triangulados por Delaunay, ou triângulos explícitos.")]
    public static class TriSurfaces
    {
        [Recipe("Medições dispersas + Delaunay", "Sem triângulos, os pontos (x, y) são triangulados por Delaunay; marcadores mostram as amostras.")]
        public static void ScatteredMeasurements(Plot plot)
        {
            var random = new Random(7);
            int n = 400;
            var xs = new double[n];
            var ys = new double[n];
            var zs = new double[n];
            for (int i = 0; i < n; i++)
            {
                double x = random.NextDouble() * 10, y = random.NextDouble() * 8;
                xs[i] = x;
                ys[i] = y;
                zs[i] = 120 * Math.Exp(-((x - 3) * (x - 3) + (y - 5) * (y - 5)) / 4)
                      + 70 * Math.Exp(-((x - 7.5) * (x - 7.5) + (y - 2.5) * (y - 2.5)) / 3)
                      + 8 * Math.Sin(1.3 * x) * Math.Cos(1.1 * y) + 20;
            }
            var terrain = plot.Add.TriSurface(xs, ys, zs);
            terrain.ShowMarkers(MarkerShape.FilledCircle, 3);
            plot.Add.Colorbar(terrain, "Altitude [m]");
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.SetLabels("Leste [km]", "Norte [km]", "Altitude [m]");
            plot.Camera.Azimuth = -30;
            plot.Camera.Elevation = 35;
        }

        [Recipe("Triângulos explícitos", "Passe os índices (3 por triângulo) para malhas que não são z = f(x, y): aqui um octaedro.", Svg = true)]
        public static void ExplicitTriangles(Plot plot)
        {
            double[] xs = { 1, -1, 0, 0, 0, 0 };
            double[] ys = { 0, 0, 1, -1, 0, 0 };
            double[] zs = { 0, 0, 0, 0, 1, -1 };
            int[] triangles =
            {
                0, 2, 4,  2, 1, 4,  1, 3, 4,  3, 0, 4,
                2, 0, 5,  1, 2, 5,  3, 1, 5,  0, 3, 5,
            };
            var octahedron = plot.Add.TriSurface(xs, ys, zs, triangles);
            octahedron.Colormap = new Jet();
            octahedron.ShowEdges = true;
            octahedron.EdgeLineStyle.Color = Colors.Black;
            octahedron.ShowMarkers(MarkerShape.FilledSquare, 8);
            plot.Axes.EqualScale = true;
        }
    }

    [CookbookCategory(5, "scatter", "Pontos e linhas", "Scatter3D: marcadores em pixels de tela (formas do ScottPlot), linhas e cores por colormap.")]
    public static class Scatter
    {
        [Recipe("Formas de marcador", "Todas as MarkerShape; o tamanho é sempre em pixels, independente do zoom.", Svg = true)]
        public static void MarkerShapes(Plot plot)
        {
            MarkerShape[] shapes = (MarkerShape[])Enum.GetValues(typeof(MarkerShape));
            for (int s = 1; s < shapes.Length; s++)
            {
                var xs = new double[6];
                var ys = new double[6];
                var zs = new double[6];
                for (int i = 0; i < 6; i++) { xs[i] = i; ys[i] = 0; zs[i] = -s; }
                var row = plot.Add.Scatter(xs, ys, zs);
                row.MarkerShape = shapes[s];
                row.MarkerSize = 12;
                row.LineWidth = 1;
                row.LegendText = shapes[s].ToString();
            }
            plot.Legend.IsVisible = true;
            plot.SetView(ViewPreset.XZ);
        }

        [Recipe("Linha colorida pelo tempo: atrator de Lorenz", "Colormap numa Scatter3D colore os vértices pela ordem (tempo).")]
        public static void Lorenz(Plot plot)
        {
            double[] xs, ys, zs;
            SampleData.Lorenz(8000, 0.005, out xs, out ys, out zs);
            var line = plot.Add.ScatterLine(xs, ys, zs);
            line.Colormap = new Viridis();
            line.LineWidth = 1.2f;
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.SetLabels("x", "y", "z");
            plot.Title("Atrator de Lorenz (RK4, dt = 0.005)");
            plot.Camera.Azimuth = -45;
            plot.Camera.Elevation = 20;
        }

        [Recipe("Duas nuvens com legenda", "Uma cor por série (paleta Category10), marcadores abertos e fechados.", Svg = true)]
        public static void TwoClusters(Plot plot)
        {
            var random = new Random(3);
            var a = plot.Add.ScatterPoints(SampleData.RandomNormal(random, 150, 0, 0.6), SampleData.RandomNormal(random, 150, 0, 0.6), SampleData.RandomNormal(random, 150, 0, 0.6));
            a.MarkerShape = MarkerShape.FilledCircle;
            a.MarkerSize = 6;
            a.LegendText = "Classe A";
            var b = plot.Add.ScatterPoints(SampleData.RandomNormal(random, 150, 2, 0.5), SampleData.RandomNormal(random, 150, 1.5, 0.5), SampleData.RandomNormal(random, 150, 1, 0.5));
            b.MarkerShape = MarkerShape.OpenTriangleUp;
            b.MarkerSize = 8;
            b.LegendText = "Classe B";
            plot.Legend.IsVisible = true;
        }
    }
}
