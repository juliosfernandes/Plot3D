[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Malhas de triângulos

TriSurface3D: pontos irregulares triangulados por Delaunay, ou triângulos explícitos.

Receitas desta página:

- [Medições dispersas + Delaunay](#trisurface-scattered-measurements)
- [Triângulos explícitos](#trisurface-explicit-triangles)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="trisurface-scattered-measurements"></a>

## Medições dispersas + Delaunay

Sem triângulos, os pontos (x, y) são triangulados por Delaunay; marcadores mostram as amostras.

<img src="../images/cookbook/trisurface-scattered-measurements.png" alt="Medições dispersas + Delaunay">

<sub>[PNG](../images/cookbook/trisurface-scattered-measurements.png) · fonte: [`TriSurfacesAndScatter.cs`](../../examples/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `TriSurfaces.ScatteredMeasurements`</sub>

```cs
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
```

<a id="trisurface-explicit-triangles"></a>

## Triângulos explícitos

Passe os índices (3 por triângulo) para malhas que não são z = f(x, y): aqui um octaedro.

<img src="../images/cookbook/trisurface-explicit-triangles.png" alt="Triângulos explícitos">

<sub>[PNG](../images/cookbook/trisurface-explicit-triangles.png) · [SVG](../images/cookbook/trisurface-explicit-triangles.svg) · fonte: [`TriSurfacesAndScatter.cs`](../../examples/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `TriSurfaces.ExplicitTriangles`</sub>

```cs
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
```

---

← [Superfícies paramétricas](parametric.md) · [Índice do cookbook](README.md) · [Pontos e linhas](scatter.md) →
