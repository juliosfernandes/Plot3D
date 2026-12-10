[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · **Interaction** · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Interaction

Every control (WinForms, Avalonia, Blazor) starts with the same mouse and keyboard bindings. They are not fixed: they
are a plain list of *responses* that you can remap, extend, replace or switch off, as in ScottPlot 5.

## Defaults

| Input | Response | Action |
|---|---|---|
| Right drag | `MouseDragRotate` | rotate (azimuth/elevation) |
| Middle drag | `MouseDragPan` | 1:1 pan |
| Wheel | `MouseWheelZoom` | zoom, keeping the point under the cursor fixed |
| Left button | | nothing: it is left free for your application |
| Mouse move | `MouseMoveHover` | hover |
| **A** | `KeyboardAutoscale` | autoscale + autozoom |
| **F** | `KeyboardAutoZoom` | reframe the camera |
| **R** / Home, **0–3**, **P** | `KeyboardViewPresets` | reset, views (iso, XY, XZ, YZ), orthographic ↔ perspective |
| **Esc** | `KeyboardClearSelection` | clear the selection |

## Changing the interactions

Each control has a `UserInputProcessor` (`controlPlot.UserInputProcessor`, `avaPlot.UserInputProcessor`, or
`((IPlotControl3D)plotView).UserInputProcessor` in Blazor). Its `UserActionResponses` list holds the responses above;
change it however you like, at any time.

```csharp
using Plot3D.Interactivity;
using Plot3D.Interactivity.UserActionResponses;

var responses = controlPlot.UserInputProcessor.UserActionResponses;

// remap: rotate with the left button instead of the right one
responses.RemoveAll(r => r is MouseDragRotate);
responses.Add(new MouseDragRotate(StandardMouseButtons.Left));

// add: click to select, double-click to autoscale, right drag to zoom
responses.Add(new SingleClickSelect(StandardMouseButtons.Left));
responses.Add(new DoubleClickAutoScale(StandardMouseButtons.Left));
responses.Add(new MouseDragZoom(StandardMouseButtons.Right));

// remove: a view that must never tilt
responses.RemoveAll(r => r is MouseDragRotate);

controlPlot.UserInputProcessor.RestoreDefaults();   // back to the defaults
controlPlot.UserInputProcessor.Disable();           // no interaction at all (Enable() turns it back on)
```

**Order matters.** Every action goes through the list from the top. The first response that claims it (returns
`ResponseInfo.RefreshPrimary`, as a drag does when it starts) receives every following action until the button is
released, and the others wait. To give your own response priority over the built-in ones, `Insert(0, ...)` it.

Ready-made responses:

| Response | Action |
|---|---|
| `MouseDragRotate(button)` | drag rotates |
| `MouseDragPan(button)` | drag pans 1:1 |
| `MouseDragZoom(button)` | drag zooms around the clicked point |
| `MouseWheelZoom()` | wheel zooms at the cursor (`ZoomFactor` per notch) |
| `SingleClickSelect(button)` | click selects (Ctrl adds to the selection) |
| `DoubleClickAutoScale(button)` | double-click autoscales and reframes |
| `MouseMoveHover()` | hover (with an optional `Filter`) |
| `KeyboardAutoscale`, `KeyboardAutoZoom`, `KeyboardViewPresets`, `KeyboardClearSelection` | the keys in the table above |

Drag responses also take a modifier: `new MouseDragPan(StandardMouseButtons.Left) { RequiredKey = StandardKeys.Shift }`
pans with Shift + left drag, which helps on touchpads.

### Snapping the rotation

```csharp
plot.Camera.Snap = true;        // off by default
plot.Camera.SnapAngle = 15;     // degrees
```

With `Snap` on, rotating with the mouse or a finger moves azimuth and elevation in steps of `SnapAngle`, counted from
zero. The axis-aligned views are multiples of 90°, so with any step that divides 90 (15, 30, 45, 90) they are easy to
land on: looking down the Z axis (elevation 90°) or straight at the XZ and YZ planes (elevation 0°, azimuth a multiple
of 90°). Small movements add up until they reach the next step. Setting `Azimuth` and `Elevation` from code is not
snapped. Both properties also appear in the property inspectors of the demos.

### Limiting the rotation

```csharp
plot.Camera.MinElevation = 0;     // never look from below the XY plane
plot.Camera.MaxElevation = 60;    // nor straight down
plot.Camera.MinAzimuth = -150;    // azimuth limits apply when both are set
plot.Camera.MaxAzimuth = 30;
plot.Camera.ClearRotationLimits();
```

The camera stays within the limits however it is moved: mouse, touch, keyboard, view presets or code. Elevation is
always kept within ±89.9°. The azimuth is not wrapped, so give its limits around the angles you use (the default view is
at −60°). To limit zoom, use `MinDistance` and `MaxDistance`.

### Your own responses

A response is one class implementing `IUserActionResponse`:

```csharp
public class MyResponse : IUserActionResponse
{
    public ResponseInfo Execute(Plot plot, IUserAction action, KeyboardState keys)
    {
        var button = action as IMouseButtonAction;   // also IMouseAction (moves), key and wheel actions
        if (button == null || button.Button != StandardMouseButtons.Left || button.IsPressed)
            return ResponseInfo.NoActionRequired;    // not mine: the next response gets it
        HitTestResult hit = plot.HitTest(button.Pixel, 8);
        // ... act on hit.Plottable, hit.Coordinates ...
        return ResponseInfo.Refresh;                 // redraw
    }

    public void ResetState(Plot plot) { }            // forget any half-finished gesture
}
```

`Execute` returns `NoActionRequired` (not handled, keep going), `Refresh` (handled, redraw) or `RefreshPrimary`
(handled, and send me every action until I return something else). The
[Mouse and keyboard recipes](cookbook/interaction.md) show complete examples: remapping, selection, locking the
rotation, clicking to mark points, probing the surface from the XY plane, and dragging data.

## Dragging data

The same mechanism lets users edit the plot with the mouse: write a response that, on button-down, hit-tests the
plot and returns `ResponseInfo.RefreshPrimary` when it hit something it owns. While primary, it receives every mouse
action until the button is released, so other responses (rotation, pan) are suspended only during that drag. Since
the left button has no default action, it is the natural choice for dragging. On each move, change the data, call `Invalidate()` on the plottable, and return `RefreshPrimary` again.

```csharp
public ResponseInfo Execute(Plot plot, IUserAction action, KeyboardState keys)
{
    var button = action as IMouseButtonAction;
    if (button != null && button.Button == StandardMouseButtons.Left)
    {
        if (button.IsPressed)
        {
            HitTestResult hit = plot.HitTest(button.Pixel, 10);
            if (hit == null || hit.Plottable != surface) return ResponseInfo.NoActionRequired;   // not ours: let others respond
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

controlPlot.UserInputProcessor.UserActionResponses.Insert(0, new MyDragResponse(surface));   // first in line
```

To keep the grabbed point under the cursor, solve for the new data position with `plot.TryGetPixel`: project the point
and a small step along each direction it may move, and solve the resulting linear system (exact in orthographic
views). The [Mouse and keyboard recipes](cookbook/interaction.md) do this for a surface vertex moving along Z and for whole objects
sliding on the floor (or lifted with Shift). Their response classes, `DragVertexZ` and `DragObjects`, are complete and
ready to copy from [`MouseAndKeyboard.cs`](../src/tests/Plot3D.Examples/Cookbook/MouseAndKeyboard.cs).

## Touch (Blazor)

`<Plot3DView>` handles touch directly. One finger rotates (it is sent as the right button). Two fingers zoom and pan at the same time: the zoom is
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

`plot.SelectAt(pixel, additive)` (or a click, once you add `SingleClickSelect`) calls `ISelectable.Select(hit, additive)` on the plottable that was hit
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
var hover = controlPlot.UserInputProcessor.UserActionResponses.OfType<MouseMoveHover>().First();
hover.Filter = p => p is ParametricSurface3D;         // only some plottables take part
plot.HoverChanged += (s, e) => status.Text = e.Current?.ToString() ?? "";
```

<table><tr>
<td><img src="images/tests/hover-sphere-face.png" width="380" alt="face hover"><br><sub>face hover</sub></td>
<td><img src="images/tests/hover-scatter-whole.png" width="380" alt="whole-object hover"><br><sub>whole-object hover</sub></td>
</tr></table>
