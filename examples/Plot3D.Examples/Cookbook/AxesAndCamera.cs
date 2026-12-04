using System;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(6, "axes", "Eixos, ticks e grades", "Estilos MATLAB e matplotlib, direção e comprimento dos ticks, ticks menores, grades maior e menor, box, limites, escala igual e eixos ocultos.")]
    public static class AxesRecipes
    {
        [Recipe("Estilo MATLAB", "ApplyStyle(Matlab): ticks para fora, box nos planos de trás, grade cinza clara, sem painéis.")]
        public static void MatlabStyle(Plot plot)
        {
            var s = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
            s.ShowEdges = true;
            s.EdgeLineStyle.Color = new Color(0, 0, 0, 90);
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.SetLabels("x", "y", "z");
            plot.Add.Colorbar(s);
            plot.Title("peaks(49)");
            plot.Camera.Azimuth = -37.5f;
            plot.Camera.Elevation = 30;
        }

        [Recipe("Estilo matplotlib", "ApplyStyle(Matplotlib): painéis cinza nos planos de trás.")]
        public static void MatplotlibStyle(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Axes.ApplyStyle(AxesStyle.Matplotlib);
            plot.Axes.SetLabels("x", "y", "z");
        }

        [Recipe("Ticks menores e grade menor", "ShowMinorTicks em cada eixo e grade menor pontilhada (MATLAB: XMinorTick, XMinorGrid).")]
        public static void MinorTicksAndGrid(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            foreach (IAxis3D axis in new[] { plot.Axes.XAxis, plot.Axes.YAxis, plot.Axes.ZAxis })
                axis.ShowMinorTicks = true;
            plot.Axes.DefaultGrid.SetMinor(true);
        }

        [Recipe("Ticks para dentro, longos, grade tracejada", "TickDirection.In, TickLength (fração do maior eixo na tela) e LinePattern.Dashed.")]
        public static void TicksInDashedGrid(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            foreach (IAxis3D axis in new[] { plot.Axes.XAxis, plot.Axes.YAxis, plot.Axes.ZAxis })
            {
                axis.TickDirection = TickDirection.In;
                axis.TickLength = 0.04f;
            }
            plot.Axes.DefaultGrid.MajorLineStyle.Pattern = LinePattern.Dashed;
            plot.Axes.DefaultGrid.MajorLineStyle.Color = new Color(0, 0, 0, 90);
        }

        [Recipe("Box completo, ticks nos dois lados", "BoxStyle.Full fecha a caixa; TickDirection.Both.")]
        public static void FullBox(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            foreach (IAxis3D axis in new[] { plot.Axes.XAxis, plot.Axes.YAxis, plot.Axes.ZAxis })
                axis.TickDirection = TickDirection.Both;
            plot.Axes.DefaultGrid.BoxStyle = BoxStyle.Full;
        }

        [Recipe("Grade só em alguns eixos", "Liga e desliga cada grade (XMajor, ZMajor, XMinor...).")]
        public static void SelectiveGrid(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.DefaultGrid.ZMajor = false;
            plot.Axes.DefaultGrid.XMinor = true;
            plot.Axes.DefaultGrid.YMinor = true;
        }

        [Recipe("Limites e rótulos", "SetLimits fixa a caixa (o autoscale não muda mais esses eixos).")]
        public static void LimitsAndLabels(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.SetLimitsZ(-10, 10);
            plot.Axes.SetLabels("Raio [m]", "Profundidade [m]", "Intensidade [lux]");
        }

        [Recipe("Escala igual", "EqualScale: uma unidade de dado tem o mesmo comprimento em X, Y e Z (MATLAB: axis equal).")]
        public static void EqualScale(Plot plot)
        {
            plot.Add.Function((x, y) => 0.3 * Math.Sin(x) * Math.Cos(y), 0, 12, 0, 4, 80, 30);
            plot.Axes.ApplyStyle(AxesStyle.Matlab);
            plot.Axes.EqualScale = true;
        }

        [Recipe("Sem eixos", "Frameless esconde eixos e grades e reduz as margens: só os plottables.")]
        public static void Frameless(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            plot.Axes.Frameless();
        }
    }

    [CookbookCategory(7, "camera", "Câmera e vistas", "Vistas predefinidas, octantes, projeção ortográfica (padrão) ou perspectiva, preencher a janela ou caixa cúbica.")]
    public static class CameraRecipes
    {
        [Recipe("Vista de cima (XY)", "SetView(ViewPreset.XY): olhando ao longo de -Z.")]
        public static void TopView(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            plot.Add.Colorbar(surface);
            plot.SetView(ViewPreset.XY);
        }

        [Recipe("Vista lateral (XZ)", "SetView(ViewPreset.XZ): perfil da superfície.")]
        public static void SideView(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            plot.SetView(ViewPreset.XZ);
        }

        [Recipe("Octante (azimute e elevação)", "Camera.Azimuth/Elevation em graus; elevação negativa olha de baixo.")]
        public static void FromBelow(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            plot.Camera.Azimuth = 135;
            plot.Camera.Elevation = -25;
        }

        [Recipe("Perspectiva", "Camera.Orthographic = false (FieldOfView em graus).")]
        public static void Perspective(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            plot.Camera.Orthographic = false;
            plot.Camera.FieldOfView = 40;
            plot.Axes.FillMode = AxesFillMode.Cube;
        }

        [Recipe("Caixa cúbica", "FillMode.Cube mantém a caixa com proporções fixas, em vez de esticar para preencher a janela.")]
        public static void CubeBox(Plot plot)
        {
            plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
            plot.Axes.FillMode = AxesFillMode.Cube;
        }
    }
}
