[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Quickstart

The simplest plots: a surface, a line, a point cloud, and several things together.

Recipes on this page:

- [Surface from a function](#quickstart-surface-from-function)
- [3D line](#quickstart-line)
- [Point cloud](#quickstart-point-cloud)
- [Several plottables, labels and a legend](#quickstart-combined)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="quickstart-surface-from-function"></a>

## Surface from a function

plot.Add.Function samples z = f(x, y) on a regular grid and colors it by height.

<img src="../images/cookbook/quickstart-surface-from-function.png" alt="Surface from a function">

<sub>[PNG](../images/cookbook/quickstart-surface-from-function.png) · source: [`Quickstart.cs`](../../src/tests/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.SurfaceFromFunction`</sub>

```cs
plot.Add.Function(SampleData.Sinc, -10, 10, -10, 10, 60, 60);
```

<a id="quickstart-line"></a>

## 3D line

plot.Add.ScatterLine connects the points in the given order.

<img src="../images/cookbook/quickstart-line.png" alt="3D line">

<sub>[PNG](../images/cookbook/quickstart-line.png) · [SVG](../images/cookbook/quickstart-line.svg) · source: [`Quickstart.cs`](../../src/tests/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.Line`</sub>

```cs
int n = 400;
var xs = new double[n];
var ys = new double[n];
var zs = new double[n];
for (int i = 0; i < n; i++)
{
    double t = i * 6 * Math.PI / (n - 1);
    xs[i] = Math.Cos(t);
    ys[i] = Math.Sin(t);
    zs[i] = t / (2 * Math.PI);
}
var helix = plot.Add.ScatterLine(xs, ys, zs);
helix.LineWidth = 2;
```

<a id="quickstart-point-cloud"></a>

## Point cloud

plot.Add.ScatterPoints draws markers only; their size is in screen pixels.

<img src="../images/cookbook/quickstart-point-cloud.png" alt="Point cloud">

<sub>[PNG](../images/cookbook/quickstart-point-cloud.png) · [SVG](../images/cookbook/quickstart-point-cloud.svg) · source: [`Quickstart.cs`](../../src/tests/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.PointCloud`</sub>

```cs
var random = new Random(0);
double[] xs = SampleData.RandomNormal(random, 500);
double[] ys = SampleData.RandomNormal(random, 500);
double[] zs = SampleData.RandomNormal(random, 500);
var cloud = plot.Add.ScatterPoints(xs, ys, zs);
cloud.MarkerSize = 5;
```

<a id="quickstart-combined"></a>

## Several plottables, labels and a legend

Each plot.Add.* call creates a plottable; the legend lists those with a LegendText.

<img src="../images/cookbook/quickstart-combined.png" alt="Several plottables, labels and a legend">

<sub>[PNG](../images/cookbook/quickstart-combined.png) · source: [`Quickstart.cs`](../../src/tests/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.Combined`</sub>

```cs
var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3, 40, 40);
surface.Colormap = new Viridis();
surface.LegendText = "sin(x)·cos(y)";

var xs = new double[100];
var ys = new double[100];
var zs = new double[100];
for (int i = 0; i < 100; i++)
{
    xs[i] = -3 + 6.0 * i / 99;
    ys[i] = 0;
    zs[i] = Math.Sin(xs[i]) + 0.05;
}
var cut = plot.Add.ScatterLine(xs, ys, zs, Colors.Red);
cut.LineWidth = 3;
cut.LegendText = "Slice y = 0";

plot.Axes.SetLabels("x", "y", "z");
plot.Title("Surface and slice");
plot.Legend.IsVisible = true;
```

---

[Cookbook index](README.md) · [Surfaces z = f(x, y)](surfaces.md) →
