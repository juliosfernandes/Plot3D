[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Surfaces z = f(x, y)

Surface3D: a regular grid in X and Y, with a colormap or a solid color, edges, markers, transparency and holes.

Recipes on this page:

- [Colormap](#surfaces-colormap)
- [Jet with edges](#surfaces-jet-with-edges)
- [Solid color](#surfaces-solid-color)
- [Explicit grid](#surfaces-explicit-grid)
- [Markers on the nodes](#surfaces-markers)
- [Transparency](#surfaces-transparency)
- [Fixed colormap range](#surfaces-colormap-range)
- [Holes with NaN](#surfaces-holes)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="surfaces-colormap"></a>

## Colormap

Each node is colored by its height through the colormap (Viridis by default).

<img src="../images/cookbook/surfaces-colormap.png" alt="Colormap">

<sub>[PNG](../images/cookbook/surfaces-colormap.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Colormap`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
surface.Colormap = new Viridis();
plot.Add.Colorbar(surface);
```

<a id="surfaces-jet-with-edges"></a>

## Jet with edges

ShowEdges draws the quad edges; the width is in pixels.

<img src="../images/cookbook/surfaces-jet-with-edges.png" alt="Jet with edges">

<sub>[PNG](../images/cookbook/surfaces-jet-with-edges.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.JetWithEdges`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 30, 30);
surface.Colormap = new Jet();
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 120);
```

<a id="surfaces-solid-color"></a>

## Solid color

SolidColor ignores the colormap; lighting reveals the shape.

<img src="../images/cookbook/surfaces-solid-color.png" alt="Solid color">

<sub>[PNG](../images/cookbook/surfaces-solid-color.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.SolidColor`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
surface.SolidColor = new Color(0, 114, 189);
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 30, 70, 110);
```

<a id="surfaces-explicit-grid"></a>

## Explicit grid

plot.Add.Surface takes the X and Y vectors and the Z[i, j] matrix (non-uniform spacing is allowed).

<img src="../images/cookbook/surfaces-explicit-grid.png" alt="Explicit grid">

<sub>[PNG](../images/cookbook/surfaces-explicit-grid.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.ExplicitGrid`</sub>

```cs
double[] xs = { 0, 0.1, 0.3, 0.6, 1.0, 1.5, 2.1, 2.8, 3.6, 4.5 };
double[] ys = { 0, 0.5, 1, 1.5, 2, 2.5, 3 };
var zs = new double[xs.Length, ys.Length];
for (int i = 0; i < xs.Length; i++)
    for (int j = 0; j < ys.Length; j++)
        zs[i, j] = Math.Exp(-xs[i] / 2) * Math.Cos(2 * ys[j]);

var surface = plot.Add.Surface(xs, ys, zs);
surface.ShowEdges = true;
plot.Axes.SetLabels("x (non-uniform)", "y", "z");
```

<a id="surfaces-markers"></a>

## Markers on the nodes

Screen-pixel markers every MarkerEvery nodes, in the colormap color.

<img src="../images/cookbook/surfaces-markers.png" alt="Markers on the nodes">

<sub>[PNG](../images/cookbook/surfaces-markers.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Markers`</sub>

```cs
var surface = plot.Add.Function(SampleData.Sinc, -8, 8, -8, 8, 41, 41);
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 60);
surface.ShowMarkers(MarkerShape.FilledCircle, 5);
surface.MarkerEvery = 2;
```

<a id="surfaces-transparency"></a>

## Transparency

Opacity < 1: triangles are sorted back to front every frame.

<img src="../images/cookbook/surfaces-transparency.png" alt="Transparency">

<sub>[PNG](../images/cookbook/surfaces-transparency.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Transparency`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
surface.Opacity = 0.55f;
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 90);
```

<a id="surfaces-colormap-range"></a>

## Fixed colormap range

ColormapRange pins the values of the end colors (handy for comparing figures).

<img src="../images/cookbook/surfaces-colormap-range.png" alt="Fixed colormap range">

<sub>[PNG](../images/cookbook/surfaces-colormap-range.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.ColormapRange`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
surface.Colormap = new Jet();
surface.ColormapRange = new CoordinateRange(-2, 2);
plot.Add.Colorbar(surface, "z (clamped at ±2)");
```

<a id="surfaces-holes"></a>

## Holes with NaN

NaN nodes produce no faces: cut arbitrary holes in the grid.

<img src="../images/cookbook/surfaces-holes.png" alt="Holes with NaN">

<sub>[PNG](../images/cookbook/surfaces-holes.png) · source: [`Surfaces.cs`](../../src/tests/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Holes`</sub>

```cs
var surface = plot.Add.Function((x, y) =>
{
    double r = Math.Sqrt(x * x + y * y);
    return r < 1 || r > 3 ? double.NaN : Math.Cos(2 * r) / r;
}, -3, 3, -3, 3, 61, 61);
surface.Colormap = new Viridis();
```

---

← [Quickstart](quickstart.md) · [Cookbook index](README.md) · [Parametric surfaces](parametric.md) →
