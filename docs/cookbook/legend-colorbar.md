[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Legend and colorbar

A legend of the plottables that have a LegendText; a MATLAB-style colorbar for any IHasColorAxis.

Recipes on this page:

- [Legend](#legend-colorbar-legend)
- [Colorbar with a title](#legend-colorbar-colorbar)
- [Colorbar for a line](#legend-colorbar-colorbar-for-line)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="legend-colorbar-legend"></a>

## Legend

Legend.IsVisible and Legend.Alignment; the entries come from LegendText.

<img src="../images/cookbook/legend-colorbar-legend.png" alt="Legend">

<sub>[PNG](../images/cookbook/legend-colorbar-legend.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `LegendAndColorbar.Legend`</sub>

```cs
var a = plot.Add.Function((x, y) => 0.1 * (x * x + y * y), -3, 3, -3, 3, 25, 25);
a.SolidColor = new Color(31, 119, 180);
a.LegendText = "Paraboloid";
var b = plot.Add.Function((x, y) => 2 + 0.5 * Math.Sin(2 * x), -3, 3, -3, 3, 25, 25);
b.SolidColor = new Color(255, 127, 14);
b.Opacity = 0.6f;
b.LegendText = "Wave (60%)";
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
```

<a id="legend-colorbar-colorbar"></a>

## Colorbar with a title

plot.Add.Colorbar(source, title): as tall as the plot area; reserves room on the right.

<img src="../images/cookbook/legend-colorbar-colorbar.png" alt="Colorbar with a title">

<sub>[PNG](../images/cookbook/legend-colorbar-colorbar.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `LegendAndColorbar.Colorbar`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
surface.Colormap = new Jet();
plot.Add.Colorbar(surface, "Pressure [kPa]");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
```

<a id="legend-colorbar-colorbar-for-line"></a>

## Colorbar for a line

A Scatter3D with a colormap can also feed a colorbar.

<img src="../images/cookbook/legend-colorbar-colorbar-for-line.png" alt="Colorbar for a line">

<sub>[PNG](../images/cookbook/legend-colorbar-colorbar-for-line.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `LegendAndColorbar.ColorbarForLine`</sub>

```cs
double[] xs, ys, zs;
SampleData.Lorenz(6000, 0.005, out xs, out ys, out zs);
var line = plot.Add.ScatterLine(xs, ys, zs);
line.Colormap = new Jet();
plot.Add.Colorbar(line, "z");
```

---

← [Text](text.md) · [Cookbook index](README.md) · [Colormaps and palettes](colors.md) →
