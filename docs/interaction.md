[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · **Interaction** · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Interaction

Every control (WinForms, Avalonia, Blazor) has the same default interactions. They are a list of responses in
`UserInputProcessor.UserActionResponses` that you can remove, remap or extend, as in ScottPlot 5.

## Defaults

| Input | Response | Action |
|---|---|---|
| Left drag | `MouseDragRotate` | rotate (azimuth/elevation) |
| Middle drag, or Shift + left drag | `MouseDragPan` | 1:1 pan |
| Wheel | `MouseWheelZoom` | zoom, keeping the point under the cursor fixed |
| Right drag | `MouseDragZoom` | zoom around the clicked point |
| Double-click, **A** | `DoubleClickAutoScale`, `KeyboardAutoscale` | autoscale + autozoom |
| **F** | `KeyboardAutoZoom` | reframe the camera |
| **R** / Home, **0–3**, **P** | | reset, views (iso, XY, XZ, YZ), orthographic ↔ perspective |
| Click (Ctrl = add), **Esc** | `SingleClickSelect` | selection |
| Mouse move | `MouseMoveHover` | hover |

```csharp
var responses = formsPlot.UserInputProcessor.UserActionResponses;
responses.RemoveAll(r => r is MouseDragZoom);                          // remove a response
responses.Add(new MouseDragRotate(StandardMouseButtons.Right));        // or map another button
formsPlot.UserInputProcessor.RestoreDefaults();
```

## Dragging data

The same mechanism lets users edit the plot with the mouse: write a response that, on button-down, hit-tests the
plot and returns `ResponseInfo.RefreshPrimary` when it hit something it owns. While primary, it receives every mouse
action until the button is released, so rotation is suspended only during that drag; clicks elsewhere rotate as
usual. On each move, change the data, call `Invalidate()` on the plottable, and return `RefreshPrimary` again.

```csharp
public ResponseInfo Execute(Plot plot, IUserAction action, KeyboardState keys)
{
    var button = action as IMouseButtonAction;
    if (button != null && button.Button == StandardMouseButtons.Left)
    {
        if (button.IsPressed)
        {
            HitTestResult hit = plot.HitTest(button.Pixel, 10);
            if (hit == null || hit.Plottable != surface) return ResponseInfo.NoActionRequired;   // let rotation handle it
            // remember what was grabbed (hit.Index, hit.Coordinates)
            return ResponseInfo.RefreshPrimary;
        }
        // button released: stop dragging
        return ResponseInfo.Refresh;
    }
    // mouse move while dragging: update the data so the grabbed point follows the cursor, then
    surface.Invalidate();
    return ResponseInfo.RefreshPrimary;
}

formsPlot.UserInputProcessor.UserActionResponses.Insert(0, new MyDragResponse(surface));   // before rotation
```

To keep the grabbed point under the cursor, solve for the new data position with `plot.TryGetPixel`: project the point
and a small step along each direction it may move, and solve the resulting linear system (exact in orthographic
views). The [dragging recipes](cookbook/dragging.md) do this for a surface vertex moving along Z and for whole objects
sliding on the floor (or lifted with Shift). Their response classes, `DragVertexZ` and `DragObjects`, are complete and
ready to copy from [`Dragging.cs`](../examples/Plot3D.Examples/Cookbook/Dragging.cs).

## Touch (Blazor)

`<Plot3DView>` handles touch directly. One finger rotates. Two fingers zoom and pan at the same time: the zoom is
centered between the fingers, and moving both fingers pans the plot.

## Exact pan and zoom

Panning keeps the point you grab exactly under the cursor, and zooming keeps the point under the cursor (or between
your fingers) on the same pixel. You can drive both from code, for example from your own buttons or gestures:

```csharp
plot.PanBy(dx, dy);              // pixels
plot.ZoomAt(pixel, 0.8f);        // < 1 zooms in
```

If you write a control for another platform, render each frame with `plot.RenderScreen(backend, width, height)` so
pan, zoom and hit testing know the real canvas size.

## Hit testing

```csharp
HitTestResult hit = plot.HitTest(pixel, tolerancePx: 8);
// hit.Plottable, hit.Index, hit.Kind (Point/Vertex/Face), hit.Coordinates, hit.DistancePx, hit.Depth, hit.Tag
```

- Each `IHitTestable` returns its best candidate. The `Plot` picks the nearest in pixels and, on a tie, the one
  nearest the camera.
- `Tag` is free for the plottable to store whatever it needs (`ParametricSurface3D` stores a `QuadHitInfo` with
  indices and barycentric weights).
- **Occlusion**: opaque surfaces (`IOccluder`) hide what is behind them. A vertex behind a face, of the same surface
  or another, is never picked; the nearest visible vertex wins. Transparent surfaces hide nothing. Turn this off with
  `plot.HitTestOcclusion = false`.

Hit testing a sphere, marking only the quad nearest the camera:

<img src="images/tests/sphere-hit-test.png" width="480" alt="sphere hit test">

## Selection

`plot.SelectAt(pixel, additive)` (or a click) calls `ISelectable.Select(hit, additive)` on the plottable that was hit
and raises `plot.SelectionChanged`. Built-in plottables draw the selected elements on top.

## Hover

As the mouse moves, `plot.CurrentHover` holds what is under the cursor and `plot.HoverChanged` fires when it changes
(use it for tooltips or a status bar). The plot is only redrawn when the hovered element changes. Built-in
plottables can highlight what is under the mouse with `IsHighlightEnabled`, `HighlightTarget` (`Element` or
`Plottable`) and `HighlightColor`; custom plottables read `rp.Plot.CurrentHover` in `Render`.

```csharp
sphere.IsHighlightEnabled = true;                     // outlines the quad under the mouse
helix.IsHighlightEnabled = true;
helix.HighlightTarget = HighlightTarget.Plottable;    // highlights the whole line
var hover = formsPlot.UserInputProcessor.UserActionResponses.OfType<MouseMoveHover>().First();
hover.Filter = p => p is ParametricSurface3D;         // only some plottables take part
plot.HoverChanged += (s, e) => status.Text = e.Current?.ToString() ?? "";
```

<table><tr>
<td><img src="images/tests/hover-sphere-face.png" width="380" alt="face hover"><br><sub>face hover</sub></td>
<td><img src="images/tests/hover-scatter-whole.png" width="380" alt="whole-object hover"><br><sub>whole-object hover</sub></td>
</tr></table>
