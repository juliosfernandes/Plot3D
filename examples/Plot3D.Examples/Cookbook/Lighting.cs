using System;
using Plot3D.Colormaps;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(8, "lighting", "Iluminação", "Uma luz direcional (plot.Lighting) presa à câmera ou fixa na cena, luz ambiente por superfície e superfícies sem iluminação.")]
    public static class LightingRecipes
    {
        [Recipe("Luz padrão (camlight right)", "A luz acompanha a câmera, 30° à direita e 30° acima da direção de visão, como o camlight right do MATLAB.")]
        public static void Default(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 60, 60);
            surface.SolidColor = new Color(0, 114, 189);
        }

        [Recipe("Farol (headlight)", "AzimuthOffset = ElevationOffset = 0: luz na direção da câmera; faces de frente ficam todas claras.")]
        public static void Headlight(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 60, 60);
            surface.SolidColor = new Color(0, 114, 189);
            plot.Lighting.AzimuthOffset = 0;
            plot.Lighting.ElevationOffset = 0;
        }

        [Recipe("Luz rasante", "Ângulos grandes realçam o relevo (útil para superfícies quase planas).")]
        public static void Grazing(Plot plot)
        {
            var surface = plot.Add.Function((x, y) => 0.15 * Math.Sin(3 * x) * Math.Cos(2 * y) + 0.05 * Math.Sin(9 * x + 4 * y), -3, 3, -3, 3, 120, 120);
            surface.SolidColor = new Color(200, 170, 120);
            surface.Ambient = 0.2f;
            plot.Lighting.AzimuthOffset = 70;
            plot.Lighting.ElevationOffset = 10;
            plot.Camera.Elevation = 45;
        }

        [Recipe("Luz fixa na cena", "Lighting.SetFixed(azimute, elevação): a luz não acompanha a câmera, então o sombreado muda ao girar (aqui, luz vindo de +x).")]
        public static void FixedInScene(Plot plot)
        {
            var sphere = plot.Add.Sphere(new Coordinates3D(-1.3, 0, 0), 1, 48, 32);
            sphere.SolidColor = new Color(214, 39, 40);
            sphere.ShowEdges = false;
            sphere.Ambient = 0.15f;
            var torus = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
                1.4 + (0.8 + 0.3 * Math.Cos(v)) * Math.Cos(u), (0.8 + 0.3 * Math.Cos(v)) * Math.Sin(u), 0.3 * Math.Sin(v)),
                0, 2 * Math.PI, 0, 2 * Math.PI, 64, 24);
            torus.SolidColor = new Color(44, 160, 44);
            torus.ShowEdges = false;
            torus.Ambient = 0.15f;
            plot.Lighting.SetFixed(0, 20);
            plot.Axes.Frameless();
            plot.Axes.EqualScale = true;
            plot.Axes.FillMode = AxesFillMode.Cube;
        }

        [Recipe("Luz ambiente", "Ambient por superfície: 0.1 (sombras fortes, à esquerda) e 0.8 (quase sem sombreado, à direita).")]
        public static void Ambient(Plot plot)
        {
            var dark = plot.Add.Function((x, y) => SampleData.Peaks(x + 3.5, y), -6.5, -0.5, -3, 3, 50, 50);
            dark.SolidColor = new Color(255, 127, 14);
            dark.Ambient = 0.1f;
            dark.LegendText = "Ambient = 0.1";
            var soft = plot.Add.Function((x, y) => SampleData.Peaks(x - 3.5, y), 0.5, 6.5, -3, 3, 50, 50);
            soft.SolidColor = new Color(255, 127, 14);
            soft.Ambient = 0.8f;
            soft.LegendText = "Ambient = 0.8";
            plot.Legend.IsVisible = true;
            plot.Axes.EqualScale = true;
        }

        [Recipe("Sem iluminação", "IsLit = false desenha as cores do colormap sem sombreado: a cor de cada ponto bate exatamente com a colorbar.")]
        public static void Unlit(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 60, 60);
            surface.Colormap = new Jet();
            surface.IsLit = false;
            plot.Add.Colorbar(surface, "z");
        }

        [Recipe("Colormap com e sem luz", "A iluminação escurece as faces inclinadas e altera a leitura das cores; à esquerda com luz, à direita sem.")]
        public static void ColormapLitVsUnlit(Plot plot)
        {
            var lit = plot.Add.Function((x, y) => SampleData.Peaks(x + 3.5, y), -6.5, -0.5, -3, 3, 50, 50);
            lit.Colormap = new Viridis();
            lit.LegendText = "IsLit = true";
            var unlit = plot.Add.Function((x, y) => SampleData.Peaks(x - 3.5, y), 0.5, 6.5, -3, 3, 50, 50);
            unlit.Colormap = new Viridis();
            unlit.IsLit = false;
            unlit.LegendText = "IsLit = false";
            plot.Legend.IsVisible = true;
            plot.Axes.EqualScale = true;
        }
    }
}
