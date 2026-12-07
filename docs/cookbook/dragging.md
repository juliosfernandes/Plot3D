[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Dragging data

Custom mouse responses that edit the plot: drag a surface vertex up and down, or move whole objects. Try them in the demos; the response classes are in examples/Plot3D.Examples/Cookbook/Dragging.cs.

Recipes on this page:

- [Drag a vertex up and down](#dragging-vertex-z)
- [Move objects](#dragging-move-objects)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="dragging-vertex-z"></a>

## Drag a vertex up and down

Press on a node with the left button and drag: its z follows the mouse, so the vertex stays under the cursor (along the screen direction of the Z axis). The right button still rotates.

<img src="../images/cookbook/dragging-vertex-z.png" alt="Drag a vertex up and down">

<sub>[PNG](../images/cookbook/dragging-vertex-z.png) · source: [`Dragging.cs`](../../examples/Plot3D.Examples/Cookbook/Dragging.cs) → `Dragging.VertexZ`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 21, 21);
surface.ShowMarkers(MarkerShape.FilledCircle, 5);    // show the nodes you can grab
surface.IsHighlightEnabled = true;                   // ring on the node under the mouse
surface.ColormapRange = new CoordinateRange(-8, 8);  // colors do not shift while editing
plot.Axes.SetLimitsZ(-10, 10);                       // fixed limits: the view does not rescale mid-drag
plot.Add.Colorbar(surface, "z");

// In an app: formsPlot.UserInputProcessor.UserActionResponses.Insert(0, new DragVertexZ(surface));
RecipeInteractions.Add(plot, new DragVertexZ(surface));
```

<a id="dragging-move-objects"></a>

## Move objects

Press on the cube, the pyramid or the sphere with the left button and drag it across the floor: the point you grabbed stays under the cursor. Hold Shift to lift or lower it instead.

<img src="../images/cookbook/dragging-move-objects.png" alt="Move objects">

<sub>[PNG](../images/cookbook/dragging-move-objects.png) · source: [`Dragging.cs`](../../examples/Plot3D.Examples/Cookbook/Dragging.cs) → `Dragging.MoveObjects`</sub>

```cs
var cube = Shapes3D.Box(plot, new Coordinates3D(-2.2, -1.5, 0), new Coordinates3D(-0.8, -0.1, 1.4), new Color(31, 119, 180));
var pyramid = Shapes3D.Pyramid(plot, new Coordinates3D(1.6, -1.2, 0), 1.6, 1.8, new Color(255, 127, 14));
var sphere = plot.Add.Sphere(new Coordinates3D(0.2, 1.8, 0.9), 0.9, 32, 20);
sphere.SolidColor = new Color(44, 160, 44);
sphere.ShowEdges = false;

plot.Axes.SetLimits(-4, 4, -4, 4, 0, 3);
plot.Axes.EqualScale = true;                       // a cube looks like a cube

// In an app: formsPlot.UserInputProcessor.UserActionResponses.Insert(0, new DragObjects(cube, pyramid, new[] { sphere }));
RecipeInteractions.Add(plot, new DragObjects(cube, pyramid, new[] { sphere }));
```

---

← [Custom plottables](custom.md) · [Cookbook index](README.md) · [CFD and geometry](cfd.md) →
