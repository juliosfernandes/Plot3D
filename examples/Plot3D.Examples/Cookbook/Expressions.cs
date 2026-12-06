using System.Collections.Generic;
using Plot3D.Colormaps;
using Plot3D.Plottables;

namespace Plot3D.Examples
{
    /// <summary>A named surface z = f(x, y) typed as text, with a suggested domain and resolution.</summary>
    public sealed class ExpressionPreset
    {
        public ExpressionPreset(string name, string expression, double range, int resolution)
        {
            Name = name; Expression = expression; Range = range; Resolution = resolution;
        }

        public string Name { get; private set; }
        public string Expression { get; private set; }

        /// <summary>x and y go from -Range to +Range.</summary>
        public double Range { get; private set; }
        public int Resolution { get; private set; }
    }

    /// <summary>Functions that make good surfaces, ready to load into an <see cref="ExpressionSurface3D"/>.</summary>
    public static class ExpressionPresets
    {
        public static readonly IReadOnlyList<ExpressionPreset> All = new[]
        {
            new ExpressionPreset("Sombrero (gota d'água)", "sinc(sqrt(x^2 + y^2))", 15, 120),
            new ExpressionPreset("Interferência de duas fontes", "sinc(sqrt((x - 4)^2 + y^2)) + sinc(sqrt((x + 4)^2 + y^2))", 12, 120),
            new ExpressionPreset("Sinc separável (passa-baixa 2D)", "sinc(x) * sinc(y)", 12, 100),
            new ExpressionPreset("Espiral de três braços", "sin(sqrt(x^2 + y^2) - 3 * atan2(y, x)) * exp(-0.15 * sqrt(x^2 + y^2))", 10, 140),
            new ExpressionPreset("Rampa helicoidal", "atan2(y, x) + 0.2 * sqrt(x^2 + y^2)", 5, 100),
            new ExpressionPreset("Ackley", "-20 * exp(-0.2 * sqrt(0.5 * (x^2 + y^2))) - exp(0.5 * (cos(2 * pi * x) + cos(2 * pi * y))) + e + 20", 5, 150),
            new ExpressionPreset("Rastrigin", "20 + (x^2 - 10 * cos(2 * pi * x)) + (y^2 - 10 * cos(2 * pi * y))", 5.12, 150),
            new ExpressionPreset("Himmelblau", "(x^2 + y - 11)^2 + (x + y^2 - 7)^2", 5, 80),
            new ExpressionPreset("Sela de macaco", "x^3 - 3 * x * y^2", 2, 60),
            new ExpressionPreset("Rosácea polar", "cos(5 * atan2(y, x)) * sin(sqrt(x^2 + y^2)) * exp(-0.1 * (x^2 + y^2))", 4, 120),
            new ExpressionPreset("Dunas (cristas com abs)", "exp(-abs(x) - abs(y)) * cos(3 * (abs(x) + abs(y)))", 4, 120),
            new ExpressionPreset("Caixa de ovos", "sin(x) * cos(y)", 6.283185307179586, 80),
        };

        public static ExpressionPreset Get(string name)
        {
            foreach (var p in All) if (p.Name == name) return p;
            return All[0];
        }

        /// <summary>Adds the preset as an editable <see cref="ExpressionSurface3D"/>.</summary>
        public static ExpressionSurface3D Add(Plot plot, ExpressionPreset preset)
        {
            return plot.Add.Expression(preset.Expression, -preset.Range, preset.Range, -preset.Range, preset.Range, preset.Resolution);
        }
    }

    [CookbookCategory(13, "expression", "Funções digitadas", "ExpressionSurface3D: z = f(x, y) escrita como texto (\"sinc(sqrt(x^2 + y^2))\") e compilada pelo AlgebraicParser; expressão, domínio e resolução continuam editáveis.")]
    public static class Expressions
    {
        private static ExpressionSurface3D Show(Plot plot, string preset, IColormap colormap, float elevation = 30)
        {
            ExpressionSurface3D surface = ExpressionPresets.Add(plot, ExpressionPresets.Get(preset));
            surface.Colormap = colormap;
            surface.ShowEdges = false;
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Title(surface.Expression, 12);
            plot.Camera.Elevation = elevation;
            return surface;
        }

        [Recipe("Sombrero", "plot.Add.Expression(\"sinc(sqrt(x^2 + y^2))\", -15, 15, -15, 15, 120): pico central e anéis que decaem.")]
        public static void Sombrero(Plot plot) { Show(plot, "Sombrero (gota d'água)", new Viridis()); }

        [Recipe("Interferência de duas fontes", "Soma de dois sincs radiais: cristas construtivas e vales destrutivos entre as fontes.")]
        public static void Interference(Plot plot) { Show(plot, "Interferência de duas fontes", new Jet(), 40); }

        [Recipe("Espiral de três braços", "atan2(y, x) dá o ângulo em torno da origem; a exponencial apaga os braços nas bordas.")]
        public static void Spiral(Plot plot) { Show(plot, "Espiral de três braços", new Viridis(), 50); }

        [Recipe("Função de Ackley", "Benchmark de otimização: plano ondulado com um funil profundo no mínimo global (0, 0).")]
        public static void Ackley(Plot plot) { Show(plot, "Ackley", new Jet()); }

        [Recipe("Função de Rastrigin", "Tigela parabólica coberta por uma grade regular de mínimos locais (\"caixa de ovos\").")]
        public static void Rastrigin(Plot plot) { Show(plot, "Rastrigin", new Viridis(), 45); }

        [Recipe("Função de Himmelblau", "Quatro mínimos locais idênticos; a faixa do colormap limitada destaca os vales.")]
        public static void Himmelblau(Plot plot)
        {
            ExpressionSurface3D surface = Show(plot, "Himmelblau", new Viridis(), 35);
            surface.ColormapRange = new CoordinateRange(0, 200);
        }

        [Recipe("Sela de macaco", "x^3 - 3xy^2: três elevações e três depressões alternadas.")]
        public static void MonkeySaddle(Plot plot)
        {
            ExpressionSurface3D surface = Show(plot, "Sela de macaco", new Grayscale());
            surface.ShowEdges = true;
            surface.EdgeLineStyle.Color = new Color(0, 0, 0, 60);
        }

        [Recipe("Rosácea polar", "cos(5θ)·sin(r)·e^(-0,1r²): cinco pétalas que nascem do centro.")]
        public static void Rose(Plot plot) { Show(plot, "Rosácea polar", new Jet(), 45); }

        [Recipe("Dunas (vincos com abs)", "abs cria vincos ao longo de x = 0 e y = 0; ondas em losango.")]
        public static void Dunes(Plot plot) { Show(plot, "Dunas (cristas com abs)", new Viridis(), 40); }
    }
}
