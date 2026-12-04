using System;
using System.Collections.Generic;
using Plot3D.Colormaps;
using Plot3D.Plottables;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(3, "parametric", "Superfícies paramétricas", "ParametricSurface3D: grade (u, v) → (x, y, z), que pode dobrar e fechar. Esferas, toros, superfícies de revolução e objetos do mundo real.")]
    public static class Parametric
    {
        [Recipe("Esfera", "plot.Add.Sphere cria uma esfera com longitudes × latitudes quadriláteros.")]
        public static void Sphere(Plot plot)
        {
            var sphere = plot.Add.Sphere(new Coordinates3D(0, 0, 0), 1, 36, 24);
            sphere.ShowEdges = true;
            plot.Axes.EqualScale = true;
        }

        [Recipe("Toro", "Qualquer função (u, v) → Coordinates3D.")]
        public static void Torus(Plot plot)
        {
            var torus = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
                (2 + 0.7 * Math.Cos(v)) * Math.Cos(u),
                (2 + 0.7 * Math.Cos(v)) * Math.Sin(u),
                0.7 * Math.Sin(v)),
                0, 2 * Math.PI, 0, 2 * Math.PI, 60, 30);
            torus.EdgeLineStyle.Color = new Color(0, 0, 0, 50);
            plot.Axes.EqualScale = true;
        }

        [Recipe("Faixa de Möbius", "Superfície não orientável: a iluminação usa as duas faces.")]
        public static void Mobius(Plot plot)
        {
            var strip = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
                (1 + v / 2 * Math.Cos(u / 2)) * Math.Cos(u),
                (1 + v / 2 * Math.Cos(u / 2)) * Math.Sin(u),
                v / 2 * Math.Sin(u / 2)),
                0, 2 * Math.PI, -0.6, 0.6, 80, 10);
            strip.SolidColor = new Color(255, 127, 14);
            strip.EdgeLineStyle.Color = new Color(90, 40, 0, 120);
            plot.Axes.EqualScale = true;
        }

        [Recipe("Cor por um escalar", "ColorValues colore por qualquer valor por nó (aqui um harmônico esférico), em vez de Z.")]
        public static void ColorValues(Plot plot)
        {
            const int nu = 73, nv = 37;
            var xs = new double[nu, nv];
            var ys = new double[nu, nv];
            var zs = new double[nu, nv];
            var values = new double[nu, nv];
            for (int i = 0; i < nu; i++)
                for (int j = 0; j < nv; j++)
                {
                    double phi = 2 * Math.PI * i / (nu - 1), theta = Math.PI * j / (nv - 1);
                    xs[i, j] = Math.Sin(theta) * Math.Cos(phi);
                    ys[i, j] = Math.Sin(theta) * Math.Sin(phi);
                    zs[i, j] = Math.Cos(theta);
                    values[i, j] = Math.Pow(Math.Sin(theta), 3) * Math.Cos(3 * phi);   // Y(3,3)
                }

            var sphere = plot.Add.ParametricSurface(xs, ys, zs);
            sphere.ColorValues = values;
            sphere.Colormap = new Jet();
            sphere.ShowEdges = false;
            plot.Add.Colorbar(sphere, "Re Y₃³");
            plot.Axes.EqualScale = true;
        }

        [Recipe("Xícara", "Superfícies de revolução (corpo, chá, pires) e um tubo varrido (alça), sem eixos e com escala igual.")]
        public static void Teacup(Plot plot)
        {
            var porcelain = new Color(84, 132, 186);
            Func<double, double> outer = z => 0.30 + 0.20 * Math.Pow(Math.Max(z, 0), 0.7);

            // cup profile (radius, height): bottom → outer wall → rounded rim → inner wall → inner bottom
            var cup = new List<double[]>();
            for (int k = 0; k <= 6; k++) cup.Add(new[] { 0.27 * k / 6, 0.0 });
            for (int k = 1; k <= 30; k++) { double z = 0.98 * k / 30; cup.Add(new[] { outer(z), z }); }
            for (int k = 1; k <= 8; k++) { double a = Math.PI * k / 8; cup.Add(new[] { outer(0.98) - 0.015 + 0.015 * Math.Cos(a), 0.98 + 0.015 * Math.Sin(a) }); }
            for (int k = 1; k <= 30; k++) { double z = 0.98 - 0.9 * k / 30; cup.Add(new[] { outer(z) - 0.03, z }); }
            for (int k = 1; k <= 6; k++) cup.Add(new[] { (outer(0.08) - 0.03) * (1 - k / 6.0), 0.08 });
            Shapes.Revolve(plot, cup, 72).SolidColor = porcelain;

            // tea surface
            double teaR = outer(0.8) - 0.03;
            Shapes.Revolve(plot, new List<double[]> { new[] { 0.0, 0.8 }, new[] { teaR, 0.8 } }, 72).SolidColor = new Color(120, 66, 24);

            // saucer: a thin plate with a raised rim
            var saucer = new List<double[]>();
            for (int k = 0; k <= 16; k++) { double t = k / 16.0; saucer.Add(new[] { 0.75 * t, -0.07 + 0.05 * t * t }); }
            for (int k = 1; k <= 8; k++) { double t = k / 8.0; saucer.Add(new[] { 0.75 + 0.12 * t, -0.02 + 0.06 * t * t }); }
            for (int k = 1; k <= 8; k++) { double t = k / 8.0; saucer.Add(new[] { 0.87 - 0.12 * t, 0.05 - 0.06 * t }); }
            for (int k = 1; k <= 16; k++) { double t = k / 16.0; saucer.Add(new[] { 0.75 * (1 - t), -0.01 - 0.05 * t * t }); }
            Shapes.Revolve(plot, saucer, 96).SolidColor = porcelain;

            // handle: circular tube swept along an elliptic arc in the XZ plane
            var handle = plot.Add.ParametricSurface((t, phi) =>
            {
                double x = 0.52 + 0.25 * Math.Cos(t), z = 0.56 + 0.27 * Math.Sin(t);
                double tx = -0.25 * Math.Sin(t), tz = 0.27 * Math.Cos(t), length = Math.Sqrt(tx * tx + tz * tz);
                double nx = tz / length, nz = -tx / length;
                return new Coordinates3D(x + 0.045 * Math.Cos(phi) * nx, 0.045 * Math.Sin(phi), z + 0.045 * Math.Cos(phi) * nz);
            }, 1.75, -1.75, 0, 2 * Math.PI, 48, 20);
            handle.SolidColor = porcelain;
            handle.ShowEdges = false;

            plot.Axes.Frameless();
            plot.Axes.EqualScale = true;
            plot.Axes.FillMode = AxesFillMode.Cube;
            plot.Camera.Azimuth = -60;
            plot.Camera.Elevation = 28;
        }

        [Recipe("Vaso (superfície de revolução com Shapes.Revolve)", "Um perfil (raio, altura) girado em torno de Z; o helper está em Shapes.cs.")]
        public static void Vase(Plot plot)
        {
            var profile = new List<double[]>();
            for (int k = 0; k <= 60; k++)
            {
                double z = 2.0 * k / 60;
                profile.Add(new[] { 0.45 + 0.25 * Math.Sin(2.4 * z + 0.6) + 0.1 * z, z });
            }
            ParametricSurface3D vase = Shapes.Revolve(plot, profile, 64);
            vase.Colormap = new Viridis();
            vase.ShowEdges = true;
            vase.EdgeLineStyle.Color = new Color(0, 0, 0, 40);
            plot.Axes.EqualScale = true;
            plot.Axes.Frameless();
        }
    }

    /// <summary>Geometry helpers used by the recipes.</summary>
    public static class Shapes
    {
        /// <summary>Surface of revolution around Z from a profile of (radius, height) points.</summary>
        public static ParametricSurface3D Revolve(Plot plot, IList<double[]> profile, int segments)
        {
            int nu = segments + 1, nv = profile.Count;
            var xs = new double[nu, nv];
            var ys = new double[nu, nv];
            var zs = new double[nu, nv];
            for (int i = 0; i < nu; i++)
            {
                double a = 2 * Math.PI * i / segments;
                for (int j = 0; j < nv; j++)
                {
                    xs[i, j] = profile[j][0] * Math.Cos(a);
                    ys[i, j] = profile[j][0] * Math.Sin(a);
                    zs[i, j] = profile[j][1];
                }
            }
            var surface = plot.Add.ParametricSurface(xs, ys, zs);
            surface.ShowEdges = false;
            return surface;
        }
    }
}
