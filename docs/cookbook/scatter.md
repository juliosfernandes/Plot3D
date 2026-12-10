[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Points and lines

Scatter3D: screen-pixel markers (ScottPlot shapes), lines, and colormap colors.

Recipes on this page:

- [Marker shapes](#scatter-marker-shapes)
- [Line colored by time: the Lorenz attractor](#scatter-lorenz)
- [Two clouds with a legend](#scatter-two-clusters)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="scatter-marker-shapes"></a>

## Marker shapes

Every MarkerShape; the size is always in pixels, whatever the zoom.

<img src="../images/cookbook/scatter-marker-shapes.png" alt="Marker shapes">

<sub>[PNG](../images/cookbook/scatter-marker-shapes.png) · [SVG](../images/cookbook/scatter-marker-shapes.svg) · source: [`TriSurfacesAndScatter.cs`](../../src/tests/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `Scatter.MarkerShapes`</sub>

```cs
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
```

<a id="scatter-lorenz"></a>

## Line colored by time: the Lorenz attractor

A Colormap on a Scatter3D colors the vertices by their order (time).

<img src="../images/cookbook/scatter-lorenz.png" alt="Line colored by time: the Lorenz attractor">

<sub>[PNG](../images/cookbook/scatter-lorenz.png) · source: [`TriSurfacesAndScatter.cs`](../../src/tests/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `Scatter.Lorenz`</sub>

```cs
double[] xs, ys, zs;
SampleData.Lorenz(8000, 0.005, out xs, out ys, out zs);
var line = plot.Add.ScatterLine(xs, ys, zs);
line.Colormap = new Viridis();
line.LineWidth = 1.2f;
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x", "y", "z");
plot.Title("Lorenz attractor (RK4, dt = 0.005)");
plot.Camera.Azimuth = -45;
plot.Camera.Elevation = 20;
```

<a id="scatter-two-clusters"></a>

## Two clouds with a legend

One color per series (Category10 palette), open and filled markers.

<img src="../images/cookbook/scatter-two-clusters.png" alt="Two clouds with a legend">

<sub>[PNG](../images/cookbook/scatter-two-clusters.png) · [SVG](../images/cookbook/scatter-two-clusters.svg) · source: [`TriSurfacesAndScatter.cs`](../../src/tests/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `Scatter.TwoClusters`</sub>

```cs
var random = new Random(3);
var a = plot.Add.ScatterPoints(SampleData.RandomNormal(random, 150, 0, 0.6), SampleData.RandomNormal(random, 150, 0, 0.6), SampleData.RandomNormal(random, 150, 0, 0.6));
a.MarkerShape = MarkerShape.FilledCircle;
a.MarkerSize = 6;
a.LegendText = "Class A";
var b = plot.Add.ScatterPoints(SampleData.RandomNormal(random, 150, 2, 0.5), SampleData.RandomNormal(random, 150, 1.5, 0.5), SampleData.RandomNormal(random, 150, 1, 0.5));
b.MarkerShape = MarkerShape.OpenTriangleUp;
b.MarkerSize = 8;
b.LegendText = "Class B";
plot.Legend.IsVisible = true;
```

---

← [Triangle meshes](trisurface.md) · [Cookbook index](README.md) · [Points: grid, Delaunay or line](auto.md) →
