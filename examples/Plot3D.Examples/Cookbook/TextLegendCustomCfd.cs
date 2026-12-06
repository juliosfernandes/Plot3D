using System;
using System.Collections.Generic;
using Plot3D.Colormaps;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(9, "text", "Textos", "Título, anotações em coordenadas de tela, rótulos presos a pontos 3D e textos deitados em planos.")]
    public static class TextRecipes
    {
        [Recipe("Título e anotações nos cantos", "plot.Title e plot.Add.Annotation: posição em pixels, alinhada a um canto ou borda.")]
        public static void Annotations(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Title("Título do gráfico");
            plot.Add.Annotation("Canto superior esquerdo", Alignment.UpperLeft);
            var note = plot.Add.Annotation("max = 8.1 em (0, 1.6)", Alignment.LowerRight);
            note.FontColor = Colors.Red;
        }

        [Recipe("Rótulos em pontos 3D", "plot.Add.Text: o texto segue o ponto na tela, com marcador opcional.")]
        public static void PointLabels(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Add.Text("Pico", 0, 1.58, 8.1);
            plot.Add.Text("Vale", 0.23, -1.63, -6.5);
            var saddle = plot.Add.Text("Sela", -0.46, -0.63, 1.0);
            saddle.FontColor = new Color(214, 39, 40);
        }

        [Recipe("Texto em planos 3D", "plot.Add.PlaneText: o texto é desenhado no plano dado (direções right e up) e gira com a cena.")]
        public static void PlaneText(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Add.PlaneText("Plano XY (z = -7)", new Coordinates3D(-2.8, -2.5, -7), new Vector3d(1, 0, 0), new Vector3d(0, 1, 0), 0.5);
            plot.Add.PlaneText("Plano YZ (x = -3)", new Coordinates3D(-3, -2.5, 3), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1), 1.2);
        }
    }

    [CookbookCategory(10, "legend-colorbar", "Legenda e colorbar", "Legenda com os plottables que têm LegendText; colorbar estilo MATLAB para qualquer IHasColorAxis.")]
    public static class LegendAndColorbar
    {
        [Recipe("Legenda", "Legend.IsVisible e Legend.Alignment; os itens vêm de LegendText.")]
        public static void Legend(Plot plot)
        {
            var a = plot.Add.Function((x, y) => 0.1 * (x * x + y * y), -3, 3, -3, 3, 25, 25);
            a.SolidColor = new Color(31, 119, 180);
            a.LegendText = "Paraboloide";
            var b = plot.Add.Function((x, y) => 2 + 0.5 * Math.Sin(2 * x), -3, 3, -3, 3, 25, 25);
            b.SolidColor = new Color(255, 127, 14);
            b.Opacity = 0.6f;
            b.LegendText = "Onda (60%)";
            plot.Legend.IsVisible = true;
            plot.Legend.Alignment = Alignment.UpperLeft;
        }

        [Recipe("Colorbar com título", "plot.Add.Colorbar(fonte, título): mesma altura da área do gráfico; reserva espaço à direita.")]
        public static void Colorbar(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            surface.Colormap = new Jet();
            plot.Add.Colorbar(surface, "Pressão [kPa]");
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
        }

        [Recipe("Colorbar de uma linha", "Scatter3D com colormap também é fonte de colorbar.")]
        public static void ColorbarForLine(Plot plot)
        {
            double[] xs, ys, zs;
            SampleData.Lorenz(6000, 0.005, out xs, out ys, out zs);
            var line = plot.Add.ScatterLine(xs, ys, zs);
            line.Colormap = new Jet();
            plot.Add.Colorbar(line, "z");
        }
    }

    [CookbookCategory(11, "custom", "Plottables customizados", "Como criar um plottable novo herdando de Plottable3DBase. O código completo do Quiver3D está em examples/Plot3D.Examples/Quiver3D.cs.")]
    public static class CustomPlottables
    {
        [Recipe("Quiver3D: campo de velocidade de um vórtice", "Plottable do usuário (setas coloridas por |u|) com hit test, hover e colorbar, adicionado com plot.Add.Plottable.")]
        public static void VortexQuiver(Plot plot)
        {
            // straight vortex filament along z (regularized core) + uniform flow along x
            const double gamma = 2 * Math.PI, uInf = 0.25, core = 0.3;
            var origins = new List<Coordinates3D>();
            var vectors = new List<Coordinates3D>();
            for (double x = -2; x <= 2.001; x += 0.5)
                for (double y = -2; y <= 2.001; y += 0.5)
                    for (double z = 0; z <= 2.001; z += 1)
                    {
                        double k = gamma / (2 * Math.PI * (x * x + y * y + core * core));
                        origins.Add(new Coordinates3D(x, y, z));
                        vectors.Add(new Coordinates3D(-k * y + uInf, k * x, 0));
                    }

            var quiver = plot.Add.Plottable(new Quiver3D(origins.ToArray(), vectors.ToArray()) { Scale = 0.35 });
            quiver.LegendText = "Velocidade";
            quiver.IsHighlightEnabled = true;

            var filament = plot.Add.ScatterLine(new[] { 0.0, 0.0 }, new[] { 0.0, 0.0 }, new[] { -0.2, 2.2 }, Colors.Red);
            filament.LineWidth = 4;
            filament.LegendText = "Filamento";

            plot.Add.Colorbar(quiver, "|u|");
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.EqualScale = true;
            plot.Legend.IsVisible = true;
            plot.Legend.Alignment = Alignment.UpperLeft;
            plot.Camera.Azimuth = -35;
            plot.Camera.Elevation = 40;
        }

        /// <summary>
        /// Velocity of a straight vortex filament along z (circulation Γ) on the plane z = 0, from the Biot–Savart law:
        /// u = Γ / (2π r²) (−y, x), |u| = Γ / (2π r). Points closer than <paramref name="minRadius"/> to the filament are
        /// left out: the field is singular at r = 0.
        /// </summary>
        private static Quiver3D BiotSavartVortex(Plot plot, double gamma, double minRadius)
        {
            var origins = new List<Coordinates3D>();
            var vectors = new List<Coordinates3D>();
            for (double x = -2; x <= 2.001; x += 0.25)
                for (double y = -2; y <= 2.001; y += 0.25)
                {
                    double r2 = x * x + y * y;
                    if (r2 < minRadius * minRadius) continue;   // no arrows inside the minimum radius
                    double k = gamma / (2 * Math.PI * r2);
                    origins.Add(new Coordinates3D(x, y, 0));
                    vectors.Add(new Coordinates3D(-k * y, k * x, 0));
                }
            var quiver = plot.Add.Plottable(new Quiver3D(origins.ToArray(), vectors.ToArray()));
            quiver.LegendText = "u (Biot–Savart)";
            quiver.IsHighlightEnabled = true;

            // the excluded core, and the filament
            var circle = new List<double[]>();
            for (int k = 0; k <= 72; k++) { double a = 2 * Math.PI * k / 72; circle.Add(new[] { minRadius * Math.Cos(a), minRadius * Math.Sin(a) }); }
            var core = plot.Add.ScatterLine(circle.ConvertAll(p => p[0]).ToArray(), circle.ConvertAll(p => p[1]).ToArray(), new double[circle.Count], new Color(200, 40, 40));
            core.LineWidth = 1.5f;
            core.LegendText = "r mínimo = " + minRadius.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            var filament = plot.Add.ScatterLine(new[] { 0.0, 0.0 }, new[] { 0.0, 0.0 }, new[] { -0.6, 0.6 }, Colors.Red);
            filament.LineWidth = 4;
            filament.LegendText = "Filamento (Γ = " + gamma.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + ")";

            plot.Add.Colorbar(quiver, "|u|");
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.EqualScale = true;
            plot.Axes.SetLimitsZ(-0.6, 0.6);
            plot.Legend.IsVisible = true;
            plot.Legend.Alignment = Alignment.UpperLeft;
            plot.Camera.Azimuth = -30;
            plot.Camera.Elevation = 60;
            return quiver;
        }

        [Recipe("Vórtice de Biot–Savart: setas em pixels", "Quiver3D com SizeMode = Pixels: todas as setas têm 18 px na tela, em qualquer zoom; a cor mostra |u| = Γ/(2πr). Sem setas dentro do raio mínimo.")]
        public static void BiotSavartPixels(Plot plot)
        {
            Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
            quiver.SizeMode = ArrowSizeMode.Pixels;
            quiver.ArrowLengthPx = 18;
        }

        [Recipe("Vórtice de Biot–Savart: setas na escala do modelo", "Quiver3D com SizeMode = Data: comprimento = |u| × Scale em unidades do gráfico (cresce com o zoom e cai com 1/r); o raio mínimo limita a seta mais longa.")]
        public static void BiotSavartData(Plot plot)
        {
            Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
            quiver.SizeMode = ArrowSizeMode.Data;
            quiver.Scale = 0.6;   // the longest arrow (at the minimum radius) is |u|max × 0.6 ≈ 0.32 units
        }

        [Recipe("Bolhas 5D: x, y, z, cor e tamanho", "Bubble3D (plottable do usuário): uma esfera iluminada por amostra; a cor mostra um valor e o volume outro. Raios em fração da caixa, redondos com eixos de unidades diferentes.")]
        public static void Bubbles(Plot plot)
        {
            // synthetic "cities": position (km, km, altitude m), temperature (color) and population (size)
            var random = new Random(7);
            int n = 70;
            var centers = new Coordinates3D[n];
            var temperature = new double[n];
            var population = new double[n];
            for (int i = 0; i < n; i++)
            {
                double x = random.NextDouble() * 400, y = random.NextDouble() * 300;
                double altitude = 200 + 1400 * Math.Exp(-((x - 260) * (x - 260) + (y - 120) * (y - 120)) / 9000.0) + 120 * random.NextDouble();
                centers[i] = new Coordinates3D(x, y, altitude);
                temperature[i] = 30 - altitude / 160 + 2 * random.NextDouble();       // colder up the mountain
                population[i] = Math.Pow(10, 3 + 3 * random.NextDouble());            // 1 thousand to 1 million
            }

            var bubbles = plot.Add.Plottable(new Bubble3D(centers, temperature, population) { Colormap = new Jet() });
            bubbles.LegendText = "Cidades (volume proporcional à população)";
            bubbles.IsHighlightEnabled = true;
            plot.Add.Colorbar(bubbles, "Temperatura [°C]");
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.SetLabels("x [km]", "y [km]", "altitude [m]");
            plot.Legend.IsVisible = true;
            plot.Legend.Alignment = Alignment.UpperLeft;
            plot.Camera.Azimuth = -40;
            plot.Camera.Elevation = 25;
        }

        [Recipe("Vórtice de Biot–Savart: pixels proporcionais a |u|", "Quiver3D com SizeMode = Pixels e PixelLengthByMagnitude: a seta mais rápida tem 28 px e as outras |u|/|u|max disso, em qualquer zoom.")]
        public static void BiotSavartPixelsByMagnitude(Plot plot)
        {
            Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
            quiver.SizeMode = ArrowSizeMode.Pixels;
            quiver.ArrowLengthPx = 28;
            quiver.PixelLengthByMagnitude = true;
        }
    }

    [CookbookCategory(12, "cfd", "CFD e geometria", "Geometrias com escala preservada (EqualScale + Cube), sem eixos, coloridas por um campo escalar.")]
    public static class Cfd
    {
        [Recipe("Asa NACA 0012 com Cp", "Grade (corda × envergadura, as duas semiasas) com ColorValues = Cp; o Cp é ilustrativo (aerofólio fino × carga elíptica).")]
        public static void WingPressure(Plot plot)
        {
            const double span = 3, alpha = 6 * Math.PI / 180;
            const int nu = 81, nv = 81;
            var xs = new double[nu, nv];
            var ys = new double[nu, nv];
            var zs = new double[nu, nv];
            var cp = new double[nu, nv];
            for (int i = 0; i < nu; i++)
            {
                double u = 2 * Math.PI * i / (nu - 1);          // cosine spacing: upper TE → LE → lower TE
                double x = 0.5 * (1 + Math.Cos(u));
                bool upper = u <= Math.PI;
                double yt = 0.6 * (0.2969 * Math.Sqrt(x) - 0.1260 * x - 0.3516 * x * x + 0.2843 * x * x * x - 0.1036 * x * x * x * x);
                for (int j = 0; j < nv; j++)
                {
                    double s = 2.0 * j / (nv - 1) - 1, eta = Math.Abs(s);   // -1 (left tip) .. 1 (right tip)
                    double chord = 1 - 0.45 * eta, sweep = 0.35 * eta;
                    double tip = Math.Sqrt(Math.Max(0, 1 - Math.Pow(eta, 8)));   // closes the tip
                    xs[i, j] = sweep + chord * x;
                    ys[i, j] = span * s;
                    zs[i, j] = (upper ? 1 : -1) * yt * chord * tip;

                    double xc = Math.Max(x, 2e-3);
                    double loading = 4 * alpha * Math.Sqrt((1 - xc) / xc) * Math.Sqrt(Math.Max(0, 1 - eta * eta));
                    double value = -0.5 * yt / 0.06 + (upper ? -0.5 : 0.5) * loading;
                    cp[i, j] = Math.Max(-3, Math.Min(1, value));
                }
            }

            var wing = plot.Add.ParametricSurface(xs, ys, zs);
            wing.ColorValues = cp;
            wing.Colormap = new Jet();
            wing.ShowEdges = false;
            wing.IsHighlightEnabled = true;
            plot.Add.Colorbar(wing, "Cp");
            plot.Title("NACA 0012, α = 6° (Cp ilustrativo)");
            plot.Axes.Frameless();
            plot.Axes.EqualScale = true;
            plot.Axes.FillMode = AxesFillMode.Cube;
            plot.Camera.Azimuth = -140;
            plot.Camera.Elevation = 28;
        }

        [Recipe("Corpo com malha de painéis", "Elipsoide 4 × 1 × 0.5 com as arestas dos painéis e uma esfera de referência: a escala é preservada.")]
        public static void PanelBody(Plot plot)
        {
            var body = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
                4 * Math.Cos(u) * Math.Sin(v), Math.Sin(u) * Math.Sin(v), 0.5 * Math.Cos(v)),
                0, 2 * Math.PI, 0, Math.PI, 48, 24);
            body.SolidColor = new Color(200, 205, 215);
            body.EdgeLineStyle.Color = new Color(0, 0, 0, 140);

            var sphere = plot.Add.Sphere(new Coordinates3D(0, 2.5, 0), 0.5, 32, 16);
            sphere.SolidColor = new Color(214, 39, 40);
            sphere.ShowEdges = false;

            plot.Axes.Frameless();
            plot.Axes.EqualScale = true;
            plot.Axes.FillMode = AxesFillMode.Cube;
            plot.Camera.Azimuth = -50;
            plot.Camera.Elevation = 25;
        }

        [Recipe("Camadas transparentes", "Superfície opaca + duas translúcidas com arestas, ordenadas por profundidade a cada quadro.")]
        public static void TransparentLayers(Plot plot)
        {
            var bottom = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            bottom.ShowEdges = false;

            var plane = plot.Add.Function((x, y) => 2 + 0.25 * x, -3, 3, -3, 3, 16, 16);
            plane.SolidColor = new Color(214, 39, 40);
            plane.Opacity = 0.35f;
            plane.ShowEdges = true;
            plane.EdgeLineStyle.Color = new Color(120, 0, 0, 120);
            plane.LegendText = "Plano (35%)";

            var cap = plot.Add.Function((x, y) => 6 - 0.15 * (x * x + y * y), -3, 3, -3, 3, 24, 24);
            cap.SolidColor = new Color(31, 119, 180);
            cap.Opacity = 0.3f;
            cap.ShowEdges = true;
            cap.EdgeLineStyle.Color = new Color(0, 40, 90, 110);
            cap.LegendText = "Paraboloide (30%)";

            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Legend.IsVisible = true;
            plot.Camera.Elevation = 25;
        }
    }
}
