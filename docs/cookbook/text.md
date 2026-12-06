[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Text

A title, annotations in screen coordinates, labels pinned to 3D points, and text lying on planes.

Recipes on this page:

- [Title and corner annotations](#text-annotations)
- [Labels on 3D points](#text-point-labels)
- [Text on 3D planes](#text-plane-text)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="text-annotations"></a>

## Title and corner annotations

plot.Title and plot.Add.Annotation: positioned in pixels, aligned to a corner or an edge.

<img src="../images/cookbook/text-annotations.png" alt="Title and corner annotations">

<sub>[PNG](../images/cookbook/text-annotations.png) · source: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `TextRecipes.Annotations`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Title("Plot title");
plot.Add.Annotation("Upper left corner", Alignment.UpperLeft);
var note = plot.Add.Annotation("max = 8.1 at (0, 1.6)", Alignment.LowerRight);
note.FontColor = Colors.Red;
```

<a id="text-point-labels"></a>

## Labels on 3D points

plot.Add.Text: the text follows the point on screen, with an optional marker.

<img src="../images/cookbook/text-point-labels.png" alt="Labels on 3D points">

<sub>[PNG](../images/cookbook/text-point-labels.png) · source: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `TextRecipes.PointLabels`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Add.Text("Peak", 0, 1.58, 8.1);
plot.Add.Text("Valley", 0.23, -1.63, -6.5);
var saddle = plot.Add.Text("Saddle", -0.46, -0.63, 1.0);
saddle.FontColor = new Color(214, 39, 40);
```

<a id="text-plane-text"></a>

## Text on 3D planes

plot.Add.PlaneText: the text is drawn on the given plane (right and up directions) and rotates with the scene.

<img src="../images/cookbook/text-plane-text.png" alt="Text on 3D planes">

<sub>[PNG](../images/cookbook/text-plane-text.png) · source: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `TextRecipes.PlaneText`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Add.PlaneText("XY plane (z = -7)", new Coordinates3D(-2.8, -2.5, -7), new Vector3d(1, 0, 0), new Vector3d(0, 1, 0), 0.5);
plot.Add.PlaneText("YZ plane (x = -3)", new Coordinates3D(-3, -2.5, 3), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1), 1.2);
```

---

← [Lighting](lighting.md) · [Cookbook index](README.md) · [Legend and colorbar](legend-colorbar.md) →
