[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · **Plottables** · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Plottables

Every plottable implements `IPlottable3D` (`IsVisible`, `Axes`, `LegendItems`, `GetAxisLimits()`, `Render(rp)`). The
built-in ones derive from `Plottable3DBase` and implement capability interfaces as needed:

| Plottable | Created with | `IHitTestable` | `ISelectable` | `IHasColorAxis` | `IOccluder` | `ITransparent` |
|---|---|:-:|:-:|:-:|:-:|:-:|
| `Surface3D` | `Add.Function`, `Add.Surface` | vertices | ✓ | ✓ | opaque | `Opacity` |
| `ExpressionSurface3D` | `Add.Expression` | vertices | ✓ | ✓ | opaque | `Opacity` |
| `ParametricSurface3D` | `Add.ParametricSurface`, `Add.Sphere` | faces (nearest quad) | ✓ | ✓ | opaque | `Opacity` |
| `TriSurface3D` | `Add.TriSurface` | vertices | ✓ | ✓ | opaque | `Opacity` |
| `AutoPlot3D` | `Add.Auto` | as drawn | ✓ (inner) | ✓ | as drawn | as drawn |
| `Scatter3D` | `Add.Scatter`, `ScatterLine`, `ScatterPoints` | points | ✓ | ✓ (with a colormap) | | color alpha |
| `Colorbar` | `Add.Colorbar` | | | | | |
| `Annotation` | `Add.Annotation`, `plot.Title` | | | | | |
| `Text3D` | `Add.Text` | | | | | |
| `PlaneText3D` | `Add.PlaneText` | | | | | |

## Surface3D: z = f(x, y)

A regular grid in X and Y (spacing can be non-uniform). NaN values leave holes.

| Property | Effect |
|---|---|
| `Colormap`, `ColormapRange` | color by height through any [colormap](colors.md); optional fixed range |
| `SolidColor` | a single color (ignores the colormap) |
| `Opacity` | below 1 makes the surface transparent. A color with alpha below 255 (`SolidColor`, a colormap or vertex colors) does too, with no extra setting |
| `Ambient`, `IsLit` | ambient light (0–1) and lighting on/off (see [Lighting](lighting.md)) |
| `ShowEdges`, `EdgeLineStyle` | quad edges (width in pixels) |
| `ShowMarkers(shape, size)`, `MarkerEvery`, `MarkersUseColormap` | markers on the nodes (size in pixels) |
| `LegendText`, `IsHighlightEnabled`, `HighlightTarget`, `HighlightColor` | legend and hover |

<table><tr>
<td><img src="images/cookbook/surfaces-colormap.png" width="250" alt="colormap"></td>
<td><img src="images/cookbook/surfaces-markers.png" width="250" alt="markers"></td>
<td><img src="images/cookbook/surfaces-holes.png" width="250" alt="holes"></td>
</tr></table>

Recipes: [Surfaces](cookbook/surfaces.md).

## ExpressionSurface3D: z = f(x, y) typed as text

A `Surface3D` whose function is a string, compiled to IL by the built-in `AlgebraicParser`. It is handy for
calculators, teaching tools and any UI where users type their own function. The live demo has an editor for it.

```csharp
var surface = plot.Add.Expression("sinc(sqrt(x^2 + y^2))", -15, 15, -15, 15, resolution: 120);

string error;
if (!surface.TrySetExpression(textBox.Text, out error))   // keeps the old function on error
    status.Text = error;
surface.SetDomain(-5, 5, -5, 5);
surface.Resolution = 200;
```

| Property / method | Effect |
|---|---|
| `Expression` | the function text; setting an invalid one throws (use `TrySetExpression` for user input) |
| `TrySetExpression(text, out error)`, `LastError` | validate and apply, or report the parse error |
| `XMin`, `XMax`, `YMin`, `YMax`, `SetDomain(...)` | the sampled domain |
| `Resolution` | samples per axis (2–400) |

Syntax: `+ - * / % ^`, parentheses, `sin cos tan asin acos atan sinh cosh tanh sqrt abs exp ln log ceil floor sinc`,
`max(a, b) min(a, b) pow(a, b) atan2(y, x)` and the constants `pi` and `e`. Points where the function is not finite
(for example `ln` of a negative number) become holes.

<table><tr>
<td><img src="images/cookbook/expression-sombrero.png" width="250" alt="sombrero"></td>
<td><img src="images/cookbook/expression-spiral.png" width="250" alt="spiral"></td>
<td><img src="images/cookbook/expression-rose.png" width="250" alt="polar rose"></td>
</tr></table>

Recipes: [Typed functions](cookbook/expression.md).

## ParametricSurface3D: (u, v) → (x, y, z)

Surfaces that fold or close (spheres, tori, surfaces of revolution, tubes). On top of the `Surface3D` properties:

| Property | Effect |
|---|---|
| `ColorValues` | a scalar per node (pressure, temperature...) mapped through the colormap; `null` colors by Z |
| `HitTestAllFaces(pixel)` | every quad under the pixel, nearest first |
| `QuadHitInfo` (in `HitTestResult.Tag`) | the (i, j) indices, triangle and barycentric weights of the hit point |

Vertices that coincide on a seam (the closing meridian of a sphere, the seams of a torus) share one normal, so
closed bodies shade without a visible seam.

<table><tr>
<td><img src="images/cookbook/parametric-torus.png" width="250" alt="torus"></td>
<td><img src="images/cookbook/parametric-color-values.png" width="250" alt="color values"></td>
<td><img src="images/cookbook/parametric-teapot.png" width="250" alt="teapot"></td>
</tr></table>

Recipes: [Parametric surfaces](cookbook/parametric.md).

## TriSurface3D: triangle meshes

Without indices, the (x, y) points are triangulated by Delaunay. With indices (3 per triangle), any mesh works.
`VertexColors` sets one color per vertex (smoothly interpolated in every backend), and `SetVertexNormals` supplies
exact normals for imported or analytic meshes (the Utah teapot recipe uses it).

<table><tr>
<td><img src="images/cookbook/trisurface-scattered-measurements.png" width="250" alt="scattered measurements"></td>
<td><img src="images/cookbook/trisurface-explicit-triangles.png" width="250" alt="explicit triangles"></td>
</tr></table>

Recipes: [Triangle meshes](cookbook/trisurface.md).

## AutoPlot3D: let the data decide

When you have plain (x, y, z) points and do not want to decide how to plot them, `plot.Add.Auto(xs, ys, zs)` looks at
their layout:

| The points... | Drawn as | Example |
|---|---|---|
| form a complete rectangular grid (every (x, y) of an nx × ny grid once, in any order) | `Surface3D` | data exported from a grid, shuffled or not |
| are scattered samples of a surface z = f(x, y) | Delaunay `TriSurface3D` | measurements at irregular positions, an incomplete grid |
| follow each other along a path, repeat an (x, y), lie on a line in XY, or are not a function of (x, y) | `Scatter3D` line, in the given order | trajectories, a helix, a survey track |

```csharp
var auto = plot.Add.Auto(xs, ys, zs);
Console.WriteLine(auto.Kind + ": " + auto.Reason);   // e.g. "Grid: the points form a complete 30 × 25 grid"

auto.RequestedKind = AutoPlotKind.Delaunay;          // force a kind (null = decide from the data)
auto.Colormap = new Turbo();                         // surfaces; auto.LineColor and auto.LineWidth for lines
if (auto.Surface != null) auto.Surface.ShowEdges = true;   // the drawing plottable: Surface, TriSurface or Line
```

The detection is also available on its own, without plotting: `AutoPlot3D.Detect(xs, ys, zs, out reason, out grid)`.
A grid is recognized with a relative tolerance of 10⁻⁶ on x and y, so values written to text with rounding still
count. The plottable that draws is `auto.Inner`; hit tests and hover report it, not the `AutoPlot3D`.

<table><tr>
<td><img src="images/cookbook/auto-grid.png" width="250" alt="grid"></td>
<td><img src="images/cookbook/auto-scattered.png" width="250" alt="Delaunay"></td>
<td><img src="images/cookbook/auto-trajectory.png" width="250" alt="line"></td>
</tr></table>

Recipes: [Points: grid, Delaunay or line](cookbook/auto.md).

## Scatter3D: points and lines

| Property | Effect |
|---|---|
| `LineStyle`, `LineWidth`, `LineColor` | the line through the points (width in pixels) |
| `MarkerStyle`, `MarkerShape`, `MarkerSize`, `MarkerColor` | markers (ScottPlot shapes, size in pixels) |
| `Colormap` | per-vertex color along the series (and a colorbar source) |

<table><tr>
<td><img src="images/cookbook/scatter-marker-shapes.png" width="250" alt="marker shapes"></td>
<td><img src="images/cookbook/scatter-lorenz.png" width="250" alt="Lorenz attractor"></td>
<td><img src="images/cookbook/scatter-two-clusters.png" width="250" alt="two clusters"></td>
</tr></table>

Recipes: [Points and lines](cookbook/scatter.md).

## Moving and rotating: Transform

Every plottable built on `Plottable3DBase` (surfaces, meshes, scatters, `AutoPlot3D`) has a `Transform` that places
its data on the axes without changing it. The data stays in its own coordinates (the body frame) and each point is
drawn at `Pivot + Translation + Rotation · Scale · (point − Pivot)`:

```csharp
var aircraft = plot.Add.TriSurface(xs, ys, zs, triangles);   // built once, in body coordinates
aircraft.Transform.Pivot = new Coordinates3D(cgX, cgY, cgZ);  // rotate about the center of gravity

// each frame of an animation:
aircraft.Transform.SetRotation(roll, pitch, yaw);             // degrees about X, Y, Z
aircraft.Transform.Translation = new Coordinates3D(dx, dy, dz);
controlPlot.Refresh();                                         // no Invalidate: nothing is rebuilt
```

| Member | Effect |
|---|---|
| `Translation` | displacement of the whole body (data units) |
| `Rotation` | orientation as a `System.Numerics.Quaternion`; set it with `SetRotation(roll, pitch, yaw)` or `Transform3D.FromAxisAngle` |
| `Pivot` | body-frame point that rotation and scale turn around; setting it alone moves nothing |
| `Scale` | scale about the pivot along each body axis, before the rotation: `new Vector3(1, 1, 2)` stretches the body along its own Z, `new Vector3(0.5f)` halves it |
| `Parent` | another transform this one is relative to: a control surface moves with the aircraft |
| `Apply`, `ApplyInverse` | convert points between the body frame and the axes |
| `Transform3D.Interpolate` | slerp between two orientations, for animations without gimbal lock |

`SetRotation` applies roll about X, then pitch about Y, then yaw about Z, all about the fixed axes and right-handed:
with the nose along +X, a positive pitch lowers it and a positive yaw turns it towards +Y.

Changing a transform costs nothing per vertex: the OpenGL backend only receives a new matrix, so meshes of any size can
move every frame. Several plottables can share one `Transform3D` instance to move as one body. Limits, hit tests
(their coordinates are on the axes), selection, hover and lighting all follow the transform.

Two things to keep in mind:

- The transform works in data units, so rotations keep shapes undistorted only when X, Y and Z have the same scale:
  set `plot.Axes.EqualScale = true` (and usually `FillMode = AxesFillMode.Cube`).
- When the axes are stretched with `plot.Axes.AxisScale` (to exaggerate a trajectory's height, say), set
  `IgnoreAxisScale = true` on the body's plottables: the stretch is undone around the body's pivot, so it keeps its true
  proportions whatever its rotation. A compensating `Transform.Scale` would only work while the body is level.
- Autoscale follows the moving body, so fix the limits with `plot.Axes.SetLimits` to keep the axes still during an
  animation.

<table><tr>
<td><img src="images/cookbook/transform-roll-pitch-yaw.png" width="250" alt="roll, pitch and yaw"></td>
<td><img src="images/cookbook/transform-parts.png" width="250" alt="parts that move with the body"></td>
<td><img src="images/cookbook/transform-trajectory.png" width="250" alt="poses along a trajectory"></td>
</tr></table>

Recipes: [Moving and rotating](cookbook/transform.md).

## Colorbar

`plot.Add.Colorbar(source, "title")` works for any `IHasColorAxis` (surfaces, scatters with a colormap, or your own
plottable). It sits on the right, as tall as the plot area, and reserves room (`IReservesPlotArea`), so the axes box
shrinks to make space. Properties: `Label`, `TickLabelStyle`, `BarWidth`, `Gap`, `TickLength`, `TickGenerator`,
`Resolution`.

## Text

| Type | Coordinates | Use |
|---|---|---|
| `Annotation` / `plot.Title` | pixels, aligned to a corner or an edge | titles, notes |
| `Text3D` | a 3D point (follows it on screen; size in pixels) | point labels |
| `PlaneText3D` | a 3D plane (`Right` and `Up` directions, height in data units) | text "painted" into the scene |

Every text accepts line breaks (`\n`, `\r\n` or `\r`): the lines are measured as one block and aligned like it (left,
centered or right), in every backend. `TextLayout.LineSpacing` sets the distance between lines (1.2 font sizes by
default).

The plot title (`plot.Title`) pushes the axes down when it is taller than one line, instead of drawing over them. Any
annotation at the top or bottom edge can do the same with `ReservesSpace = true`, and one at the middle of the left or
right edge then pushes the axes sideways, like the colorbar.

<table><tr>
<td><img src="images/cookbook/text-annotations.png" width="250" alt="annotations"></td>
<td><img src="images/cookbook/text-point-labels.png" width="250" alt="point labels"></td>
<td><img src="images/cookbook/text-plane-text.png" width="250" alt="plane text"></td>
</tr></table>

## Your own plottables

See [Custom plottables](custom-plottables.md). By deriving from `Plottable3DBase`, a new plottable gets geometry
caching, hit testing, selection, hover and export to every backend in a few lines. The repository includes two
complete examples: `Quiver3D` (vector fields) and `Bubble3D` (5D bubble plots).
