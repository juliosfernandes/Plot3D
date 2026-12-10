[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · **Custom plottables** · [CFD](cfd.md) · [Architecture](architecture.md)

# Custom plottables

A plottable is any class that implements `IPlottable3D`. The recommended way is to derive from `Plottable3DBase`,
which already handles visibility, axes, legend text, geometry caching, selection and hover. Your plottable then works
in every backend (OpenGL, SVG, Skia, PDF) and every control.

This guide builds [`Quiver3D`](../src/tests/Plot3D.Examples/Quiver3D.cs): 3D arrows colored by magnitude, with hit
testing, hover, selection and a colorbar. A second complete example, [`Bubble3D`](../src/tests/Plot3D.Examples/Bubble3D.cs),
is described at the end.

<img src="images/cookbook/custom-vortex-quiver.png" width="560" alt="Quiver3D">

## 1. The minimal contract

```csharp
public class Quiver3D : Plottable3DBase
{
    public override AxisLimits3D GetAxisLimits() { ... }   // used by autoscale
    protected override void BuildGeometry() { ... }        // builds MeshData, only when the data changes
    public override void Render(RenderPack rp) { ... }     // draws every frame
    protected override Coordinates3D GetElementCoordinates(int index) { ... } // for selection and hover
}
```

## 2. Data limits

```csharp
public override AxisLimits3D GetAxisLimits()
{
    var limits = AxisLimits3D.NoLimits;
    for (int i = 0; i < origins.Length; i++)
    {
        Coordinates3D o = origins[i], v = vectors[i];
        limits = limits.Expand(o.X, o.Y, o.Z);
        limits = limits.Expand(o.X + v.X * Scale, o.Y + v.Y * Scale, o.Z + v.Z * Scale);
    }
    return limits;
}
```

Plottables with no data in space (like a colorbar) return `AxisLimits3D.NoLimits` and do not affect autoscale.

## 3. Cached geometry

`BuildGeometry()` fills a `MeshData` **in data units**. It only runs after `Invalidate()`; rotating, zooming or
changing the axis limits rebuilds nothing.

```csharp
private readonly MeshData arrows = new MeshData();

protected override void BuildGeometry()
{
    var positions = new List<float>();   // x, y, z per vertex
    var colors = new List<float>();      // r, g, b, a per vertex (0–1)
    // ... two vertices per segment: the shaft and the two head lines, colored by the colormap ...
    arrows.Set(positions.ToArray(), colors.ToArray());
}

public void SetData(Coordinates3D[] origins, Coordinates3D[] vectors)
{
    this.origins = origins;
    this.vectors = vectors;
    Invalidate();   // the geometry is rebuilt once, at the start of the next frame
}
```

`MeshData.Set(positions, colors, normals, indices)`: colors, normals (for lighting) and indices are optional.

## 4. Drawing

```csharp
public override void Render(RenderPack rp)
{
    Prepare(rp);   // does nothing if the data has not changed
    rp.Graphics.Draw(arrows, PrimitiveKind.Lines, Axes.DataToClip, new DrawStyle { LineWidth = LineWidth });
    RenderInteractionOverlays(rp);   // hover ring + selection markers (from the base class)
}
```

To support `Transform` (moving and rotating the plottable), draw with `ModelToClip` instead of `Axes.DataToClip`,
return `ToAxes(limits)` from `GetAxisLimits`, and set `NormalMatrix = NormalMatrix` on lit draws. `HitTestElements`
and the selection and hover overlays already handle it.

`PrimitiveKind`: `Points` (pixel-sized markers, with `PointShape`/`PointSize`), `Lines`, `LineStrip`, `Triangles`
(with `Lit = true` and normals for lighting).

Useful `DrawStyle` fields:

| Field | Use |
|---|---|
| `Color` | a uniform color (without it, per-vertex colors are used) |
| `Lit`, `NormalScale`, `LightDirection`, `ViewDirection`, `Ambient` | lighting: set them from `Axes.NormalScale` and `Axes.Scene` (see [Lighting](lighting.md#custom-plottables)) |
| `Opacity` + `Depth = DepthMode.ReadOnly` | transparency (also implement `ITransparent`) |
| `PushBack` | push faces slightly back so lines on the same surface show on top |
| `Depth = DepthMode.Disabled` | draw on top of everything (overlays) |

## 5. Interaction (optional)

```csharp
public class Quiver3D : Plottable3DBase, IHitTestable, ISelectable, IHasColorAxis
{
    public HitTestResult HitTest(Pixel pixel, float tolerancePx)
    {
        return HitTestElements(pixel, tolerancePx, origins.Length);   // uses GetElementCoordinates(i)
    }

    protected override Coordinates3D GetElementCoordinates(int index) { return origins[index]; }
}
```

- `HitTestElements` projects the elements, applies the tolerance and skips those hidden behind opaque surfaces.
- `Plottable3DBase` already implements `ISelectable` (`Select`, `ClearSelection`, `IsSelected`).
- Hover: `quiver.IsHighlightEnabled = true` uses the default ring. Override `RenderElementHighlight` or
  `RenderPlottableHighlight` for another highlight. `HitTestResult.Tag` can carry anything you need.

## 6. Colorbar, legend and other capabilities

| Interface | Purpose |
|---|---|
| `IHasColorAxis` (`Colormap`, `GetColorRange()`) | be a source for `plot.Add.Colorbar(...)` |
| `CreateLegendItem()` (override) / `LegendText` | a legend entry with a line, marker or fill |
| `ITransparent` | join the transparent queue (drawn last, back to front) |
| `IOccluder` | hide elements behind you from hit testing (opaque surfaces) |
| `IRenderLast` | draw after the scene (pixel overlays, like colorbars and annotations). An `IRenderLast` that is not data (a HUD, a watermark, a control) can go in `plot.Overlays` instead of `PlottableList`: it is drawn over everything and survives clearing the plottables |
| `IReservesPlotArea` | reserve a margin in pixels (the axes box shrinks) |
| `IManagesAxisLimits` | adjust axis limits every frame (for example, a sliding window) |

## 7. Using it

```csharp
var quiver = plot.Add.Plottable(new Quiver3D(origins, vectors) { Scale = 0.35 });
quiver.LegendText = "Velocity";
quiver.IsHighlightEnabled = true;
plot.Add.Colorbar(quiver, "|u|");
```

The full recipe is in the [cookbook](cookbook/custom.md).

## 8. Example: Biot–Savart vortex, arrows in pixels or in model units

`Quiver3D` has two size modes (`SizeMode`):

| Mode | Arrow length | When you zoom |
|---|---|---|
| `ArrowSizeMode.Data` | $\lvert\mathbf{u}\rvert \times$ `Scale`, in plot units | arrows grow with the model |
| `ArrowSizeMode.Pixels` | `ArrowLengthPx` pixels (optionally $\times \lvert\mathbf{u}\rvert/\lvert\mathbf{u}\rvert_{max}$ with `PixelLengthByMagnitude`) | arrows keep their size; color shows $\lvert\mathbf{u}\rvert$ |

<table><tr>
<td><img src="images/cookbook/custom-biot-savart-pixels.png" width="380" alt="arrows in pixels"><br><sub>arrows in pixels</sub></td>
<td><img src="images/cookbook/custom-biot-savart-data.png" width="380" alt="arrows in model units"><br><sub>arrows in model units</sub></td>
</tr></table>

**The field.** The velocity induced by a vortex filament of circulation $\Gamma$ follows the Biot–Savart law:

$$\mathbf{u}(\mathbf{x}) = \frac{\Gamma}{4\pi} \int_C \frac{d\mathbf{l}' \times (\mathbf{x} - \mathbf{x}')}{\lvert \mathbf{x} - \mathbf{x}' \rvert^{3}}$$

For a straight, infinite filament along $z$, the integral gives a circular flow in the $xy$ plane:

$$u_\theta = \frac{\Gamma}{2\pi r}, \qquad \mathbf{u} = \frac{\Gamma}{2\pi r^{2}}\,(-y,\; x,\; 0), \qquad r = \sqrt{x^2 + y^2}$$

**Minimum radius.** The field is singular at $r = 0$ ($\lvert\mathbf{u}\rvert \to \infty$). The examples draw no arrows
with $r < r_{min}$ (the red circle), which also caps the largest drawn speed at
$\lvert\mathbf{u}\rvert_{max} = \Gamma / (2\pi r_{min})$: about $0.53$ for $\Gamma = 1$ and $r_{min} = 0.3$. A common
alternative in CFD is to regularize the core (a Rankine or Lamb–Oseen vortex) instead of cutting it out.

```csharp
for (double x = -2; x <= 2; x += 0.25)
    for (double y = -2; y <= 2; y += 0.25)
    {
        double r2 = x * x + y * y;
        if (r2 < rMin * rMin) continue;                 // no arrows inside the minimum radius
        double k = gamma / (2 * Math.PI * r2);          // u = Γ/(2π r²) (−y, x, 0)
        origins.Add(new Coordinates3D(x, y, 0));
        vectors.Add(new Coordinates3D(-k * y, k * x, 0));
    }
var quiver = plot.Add.Plottable(new Quiver3D(origins.ToArray(), vectors.ToArray()));
quiver.SizeMode = ArrowSizeMode.Pixels;    // or Data, with quiver.Scale = 0.6
quiver.ArrowLengthPx = 18;
```

**How pixel mode works.** In pixel mode the geometry depends on the camera, so `Render` rebuilds it every frame. For
each arrow, it projects the origin $\mathbf{o}$ and a nearby point along the arrow with
`rp.Scene.Project(Axes.DataToClip, ...)` to learn how many pixels one plot unit spans there, $s$, and draws the arrow
$L_{px} / s$ units long. Arrow heads are built perpendicular to both the arrow and the line of sight, so they always
face the camera. In `Data` mode the geometry is built once and reused until the data changes.

## 9. Example: 5D bubbles (`Bubble3D`)

Five dimensions per sample: position $(x, y, z)$, **color** (one value through the colormap, with a colorbar) and
**size** (another value). Each sample is a lit sphere (a 320-face icosphere), all in a single mesh.

<img src="images/cookbook/custom-bubbles.png" width="520" alt="5D bubbles">

```csharp
var bubbles = plot.Add.Plottable(new Bubble3D(centers, temperature, population) { Colormap = new Jet() });
plot.Add.Colorbar(bubbles, "Temperature [°C]");
```

- **Radius as a fraction of the box, not in data units.** In a bubble plot, $x$, $y$ and $z$ often have different
  units (km and m in the example), so a sphere in data units would become an ellipsoid. Each frame, the unit sphere is
  scaled by the inverse of each axis scale (`Axes.DataScale`) and its normals by the direct scale, so it stays round on
  screen whatever the axis ranges.
- **Size.** The value maps linearly to `[MinRadius, MaxRadius]`. With `VolumeProportional` (the default), the
  sphere's **volume** is proportional to the value ($r \propto \sqrt[3]{v}$), which is how people read spheres;
  without it, the radius is.
- Hit testing, hover, selection and the legend come from the base class, as in `Quiver3D`.

## Without the base class

For something very simple, implement `IPlottable3D` directly:

```csharp
public class Marker3D : IPlottable3D
{
    private readonly MeshData mesh = new MeshData();
    public Coordinates3D Location { get; set; }
    public bool IsVisible { get; set; } = true;
    public IAxes3D Axes { get; set; } = new Axes3D();
    public IEnumerable<LegendItem> LegendItems { get { return Enumerable.Empty<LegendItem>(); } }
    public AxisLimits3D GetAxisLimits() { return AxisLimits3D.NoLimits.Expand(Location.X, Location.Y, Location.Z); }

    public void Render(RenderPack rp)
    {
        mesh.Set(new[] { (float)Location.X, (float)Location.Y, (float)Location.Z });
        rp.Graphics.Draw(mesh, PrimitiveKind.Points, Axes.DataToClip,
            new DrawStyle { Color = Colors.Red, PointSize = 14, PointShape = MarkerShape.FilledDiamond });
    }
}
```
