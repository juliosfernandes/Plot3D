[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Superfícies paramétricas

ParametricSurface3D: grade (u, v) → (x, y, z), que pode dobrar e fechar. Esferas, toros, superfícies de revolução e objetos do mundo real.

Receitas desta página:

- [Esfera](#parametric-sphere)
- [Toro](#parametric-torus)
- [Faixa de Möbius](#parametric-mobius)
- [Cor por um escalar](#parametric-color-values)
- [Xícara](#parametric-teacup)
- [Vaso (superfície de revolução com Shapes.Revolve)](#parametric-vase)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="parametric-sphere"></a>

## Esfera

plot.Add.Sphere cria uma esfera com longitudes × latitudes quadriláteros.

<img src="../images/cookbook/parametric-sphere.png" alt="Esfera">

<sub>[PNG](../images/cookbook/parametric-sphere.png) · fonte: [`Parametric.cs`](../../examples/Plot3D.Examples/Cookbook/Parametric.cs) → `Parametric.Sphere`</sub>

```cs
var sphere = plot.Add.Sphere(new Coordinates3D(0, 0, 0), 1, 36, 24);
sphere.ShowEdges = true;
plot.Axes.EqualScale = true;
```

<a id="parametric-torus"></a>

## Toro

Qualquer função (u, v) → Coordinates3D.

<img src="../images/cookbook/parametric-torus.png" alt="Toro">

<sub>[PNG](../images/cookbook/parametric-torus.png) · fonte: [`Parametric.cs`](../../examples/Plot3D.Examples/Cookbook/Parametric.cs) → `Parametric.Torus`</sub>

```cs
var torus = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
    (2 + 0.7 * Math.Cos(v)) * Math.Cos(u),
    (2 + 0.7 * Math.Cos(v)) * Math.Sin(u),
    0.7 * Math.Sin(v)),
    0, 2 * Math.PI, 0, 2 * Math.PI, 60, 30);
torus.EdgeLineStyle.Color = new Color(0, 0, 0, 50);
plot.Axes.EqualScale = true;
```

<a id="parametric-mobius"></a>

## Faixa de Möbius

Superfície não orientável: a iluminação usa as duas faces.

<img src="../images/cookbook/parametric-mobius.png" alt="Faixa de Möbius">

<sub>[PNG](../images/cookbook/parametric-mobius.png) · fonte: [`Parametric.cs`](../../examples/Plot3D.Examples/Cookbook/Parametric.cs) → `Parametric.Mobius`</sub>

```cs
var strip = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
    (1 + v / 2 * Math.Cos(u / 2)) * Math.Cos(u),
    (1 + v / 2 * Math.Cos(u / 2)) * Math.Sin(u),
    v / 2 * Math.Sin(u / 2)),
    0, 2 * Math.PI, -0.6, 0.6, 80, 10);
strip.SolidColor = new Color(255, 127, 14);
strip.EdgeLineStyle.Color = new Color(90, 40, 0, 120);
plot.Axes.EqualScale = true;
```

<a id="parametric-color-values"></a>

## Cor por um escalar

ColorValues colore por qualquer valor por nó (aqui um harmônico esférico), em vez de Z.

<img src="../images/cookbook/parametric-color-values.png" alt="Cor por um escalar">

<sub>[PNG](../images/cookbook/parametric-color-values.png) · fonte: [`Parametric.cs`](../../examples/Plot3D.Examples/Cookbook/Parametric.cs) → `Parametric.ColorValues`</sub>

```cs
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
```

<a id="parametric-teacup"></a>

## Xícara

Superfícies de revolução (corpo, chá, pires) e um tubo varrido (alça), sem eixos e com escala igual.

<img src="../images/cookbook/parametric-teacup.png" alt="Xícara">

<sub>[PNG](../images/cookbook/parametric-teacup.png) · fonte: [`Parametric.cs`](../../examples/Plot3D.Examples/Cookbook/Parametric.cs) → `Parametric.Teacup`</sub>

```cs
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
```

<a id="parametric-vase"></a>

## Vaso (superfície de revolução com Shapes.Revolve)

Um perfil (raio, altura) girado em torno de Z; o helper está em Shapes.cs.

<img src="../images/cookbook/parametric-vase.png" alt="Vaso (superfície de revolução com Shapes.Revolve)">

<sub>[PNG](../images/cookbook/parametric-vase.png) · fonte: [`Parametric.cs`](../../examples/Plot3D.Examples/Cookbook/Parametric.cs) → `Parametric.Vase`</sub>

```cs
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
```

---

← [Superfícies z = f(x, y)](surfaces.md) · [Índice do cookbook](README.md) · [Malhas de triângulos](trisurface.md) →
