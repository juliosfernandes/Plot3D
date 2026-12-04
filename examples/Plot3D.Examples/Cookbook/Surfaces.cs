using System;
using Plot3D.Colormaps;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(2, "surfaces", "Superfícies z = f(x, y)", "Surface3D: grade regular em X e Y, com colormap ou cor sólida, arestas, marcadores, transparência e buracos.")]
    public static class Surfaces
    {
        [Recipe("Colormap", "A cor de cada nó vem da altura, pelo colormap (Viridis por padrão).")]
        public static void Colormap(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            surface.Colormap = new Viridis();
            plot.Add.Colorbar(surface);
        }

        [Recipe("Jet com arestas", "ShowEdges desenha as arestas dos quadriláteros; a largura é em pixels.")]
        public static void JetWithEdges(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 30, 30);
            surface.Colormap = new Jet();
            surface.ShowEdges = true;
            surface.EdgeLineStyle.Color = new Color(0, 0, 0, 120);
        }

        [Recipe("Cor sólida", "SolidColor ignora o colormap; a iluminação dá o relevo.")]
        public static void SolidColor(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            surface.SolidColor = new Color(0, 114, 189);
            surface.ShowEdges = true;
            surface.EdgeLineStyle.Color = new Color(0, 30, 70, 110);
        }

        [Recipe("Grade explícita", "plot.Add.Surface recebe os vetores X e Y e a matriz Z[i, j] (espaçamento não uniforme é permitido).")]
        public static void ExplicitGrid(Plot plot)
        {
            double[] xs = { 0, 0.1, 0.3, 0.6, 1.0, 1.5, 2.1, 2.8, 3.6, 4.5 };
            double[] ys = { 0, 0.5, 1, 1.5, 2, 2.5, 3 };
            var zs = new double[xs.Length, ys.Length];
            for (int i = 0; i < xs.Length; i++)
                for (int j = 0; j < ys.Length; j++)
                    zs[i, j] = Math.Exp(-xs[i] / 2) * Math.Cos(2 * ys[j]);

            var surface = plot.Add.Surface(xs, ys, zs);
            surface.ShowEdges = true;
            plot.Axes.SetLabels("x (não uniforme)", "y", "z");
        }

        [Recipe("Marcadores nos nós", "Marcadores em pixels de tela, a cada MarkerEvery nós, com a cor do colormap.")]
        public static void Markers(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Sinc, -8, 8, -8, 8, 41, 41);
            surface.ShowEdges = true;
            surface.EdgeLineStyle.Color = new Color(0, 0, 0, 60);
            surface.ShowMarkers(MarkerShape.FilledCircle, 5);
            surface.MarkerEvery = 2;
        }

        [Recipe("Transparência", "Opacity < 1: os triângulos são ordenados de trás para frente a cada quadro.")]
        public static void Transparency(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            surface.Opacity = 0.55f;
            surface.ShowEdges = true;
            surface.EdgeLineStyle.Color = new Color(0, 0, 0, 90);
        }

        [Recipe("Faixa fixa do colormap", "ColormapRange fixa os valores das cores extremas (útil para comparar figuras).")]
        public static void ColormapRange(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            surface.Colormap = new Jet();
            surface.ColormapRange = new CoordinateRange(-2, 2);
            plot.Add.Colorbar(surface, "z (saturado em ±2)");
        }

        [Recipe("Buracos com NaN", "Nós com NaN não geram faces: recortes arbitrários na grade.")]
        public static void NaNHoles(Plot plot)
        {
            var surface = plot.Add.Function((x, y) =>
            {
                double r = Math.Sqrt(x * x + y * y);
                return r < 1 || r > 3 ? double.NaN : Math.Cos(2 * r) / r;
            }, -3, 3, -3, 3, 61, 61);
            surface.Colormap = new Viridis();
        }
    }
}
