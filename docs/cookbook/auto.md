[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Points: grid, Delaunay or line

AutoPlot3D takes plain (x, y, z) points and decides how to draw them: a grid surface, a Delaunay surface or a line. Kind says which, Reason says why.

Recipes on this page:

- [Points that form a grid](#auto-grid)
- [Scattered measurements](#auto-scattered)
- [A grid with missing points](#auto-incomplete-grid)
- [A trajectory](#auto-trajectory)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="auto-grid"></a>

## Points that form a grid

The points come in any order (here shuffled), but every (x, y) of a 30 × 25 grid appears once: AutoPlot3D draws a grid surface.

<img src="../images/cookbook/auto-grid.png" alt="Points that form a grid">

<sub>[PNG](../images/cookbook/auto-grid.png) · source: [`AutoPoints.cs`](../../src/tests/Plot3D.Examples/Cookbook/AutoPoints.cs) → `AutoPoints.Grid`</sub>

```cs
var points = new List<double[]>();
for (int i = 0; i < 30; i++)
    for (int j = 0; j < 25; j++)
    {
        double x = -3 + 6.0 * i / 29, y = -3 + 6.0 * j / 24;
        points.Add(new[] { x, y, SampleData.Peaks(x, y) });
    }
Shuffle(points, 1);

var auto = plot.Add.Auto(Column(points, 0), Column(points, 1), Column(points, 2));
plot.Add.Annotation(auto.Kind + ": " + auto.Reason, Alignment.UpperLeft);
```

<a id="auto-scattered"></a>

## Scattered measurements

Random (x, y) positions of a surface z = f(x, y): AutoPlot3D triangulates them with Delaunay.

<img src="../images/cookbook/auto-scattered.png" alt="Scattered measurements">

<sub>[PNG](../images/cookbook/auto-scattered.png) · source: [`AutoPoints.cs`](../../src/tests/Plot3D.Examples/Cookbook/AutoPoints.cs) → `AutoPoints.Scattered`</sub>

```cs
var rand = new Random(4);
int n = 400;
var xs = new double[n];
var ys = new double[n];
var zs = new double[n];
for (int i = 0; i < n; i++)
{
    xs[i] = -3 + 6 * rand.NextDouble();
    ys[i] = -3 + 6 * rand.NextDouble();
    zs[i] = SampleData.Peaks(xs[i], ys[i]);
}
var auto = plot.Add.Auto(xs, ys, zs);
plot.Add.Annotation(auto.Kind + ": " + auto.Reason, Alignment.UpperLeft);
```

<a id="auto-incomplete-grid"></a>

## A grid with missing points

Remove some points from a grid (here a round patch) and it is no longer complete: AutoPlot3D falls back to Delaunay, whose larger triangles bridge the gap.

<img src="../images/cookbook/auto-incomplete-grid.png" alt="A grid with missing points">

<sub>[PNG](../images/cookbook/auto-incomplete-grid.png) · source: [`AutoPoints.cs`](../../src/tests/Plot3D.Examples/Cookbook/AutoPoints.cs) → `AutoPoints.IncompleteGrid`</sub>

```cs
var xs = new List<double>();
var ys = new List<double>();
var zs = new List<double>();
for (int i = 0; i < 25; i++)
    for (int j = 0; j < 25; j++)
    {
        double x = -3 + 6.0 * i / 24, y = -3 + 6.0 * j / 24;
        if (x * x + (y - 1) * (y - 1) < 0.8) continue;   // a hole in the data
        xs.Add(x);
        ys.Add(y);
        zs.Add(SampleData.Peaks(x, y));
    }
var auto = plot.Add.Auto(xs.ToArray(), ys.ToArray(), zs.ToArray());
plot.Add.Annotation(auto.Kind + ": " + auto.Reason, Alignment.UpperLeft);
```

<a id="auto-trajectory"></a>

## A trajectory

Points that follow each other along a curve (here a conical spiral) are drawn as a line through them, in order.

<img src="../images/cookbook/auto-trajectory.png" alt="A trajectory">

<sub>[PNG](../images/cookbook/auto-trajectory.png) · source: [`AutoPoints.cs`](../../src/tests/Plot3D.Examples/Cookbook/AutoPoints.cs) → `AutoPoints.Trajectory`</sub>

```cs
int n = 600;
var xs = new double[n];
var ys = new double[n];
var zs = new double[n];
for (int i = 0; i < n; i++)
{
    double t = 12 * Math.PI * i / (n - 1);
    double r = 0.2 + t / 12;
    xs[i] = r * Math.Cos(t);
    ys[i] = r * Math.Sin(t);
    zs[i] = t / 6;
}
var auto = plot.Add.Auto(xs, ys, zs);
plot.Add.Annotation(auto.Kind + ": " + auto.Reason, Alignment.UpperLeft);
```

---

← [Points and lines](scatter.md) · [Cookbook index](README.md) · [Axes, ticks and grids](axes.md) →
