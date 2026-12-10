[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Triangle meshes

TriSurface3D: scattered points triangulated by Delaunay, or explicit triangles.

Recipes on this page:

- [Scattered measurements + Delaunay](#trisurface-scattered-measurements)
- [Explicit triangles](#trisurface-explicit-triangles)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="trisurface-scattered-measurements"></a>

## Scattered measurements + Delaunay

Without triangles, the (x, y) points are triangulated by Delaunay; markers show the samples.

<img src="../images/cookbook/trisurface-scattered-measurements.png" alt="Scattered measurements + Delaunay">

<sub>[PNG](../images/cookbook/trisurface-scattered-measurements.png) · source: [`TriSurfacesAndScatter.cs`](../../src/tests/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `TriSurfaces.ScatteredMeasurements`</sub>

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
plot.Add.Colorbar(terrain, "Elevation [m]");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("East [km]", "North [km]", "Elevation [m]");
plot.Camera.Azimuth = -30;
plot.Camera.Elevation = 35;
```

<a id="trisurface-explicit-triangles"></a>

## Explicit triangles

Pass the indices (3 per triangle) for meshes that are not z = f(x, y): here an octahedron.

<img src="../images/cookbook/trisurface-explicit-triangles.png" alt="Explicit triangles">

<sub>[PNG](../images/cookbook/trisurface-explicit-triangles.png) · [SVG](../images/cookbook/trisurface-explicit-triangles.svg) · source: [`TriSurfacesAndScatter.cs`](../../src/tests/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `TriSurfaces.ExplicitTriangles`</sub>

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

← [Parametric surfaces](parametric.md) · [Cookbook index](README.md) · [Points and lines](scatter.md) →
