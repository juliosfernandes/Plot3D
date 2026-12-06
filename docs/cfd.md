[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · **CFD** · [Architecture](architecture.md)

# CFD and geometry

To show geometry and fields (panel meshes, wings, bodies), you usually want the real scale preserved, no axes, and
color from a scalar field.

<table><tr>
<td><img src="images/cookbook/cfd-wing-pressure.png" width="380" alt="wing pressure"></td>
<td><img src="images/cookbook/cfd-panel-body.png" width="380" alt="panel body"></td>
</tr></table>

## Recommended setup

```csharp
plot.Axes.Frameless();                     // no axes or grids, minimal margins
plot.Axes.EqualScale = true;               // 1 unit is the same length in X, Y and Z
plot.Axes.FillMode = AxesFillMode.Cube;    // the framing stays fixed as you rotate
plot.AutoZoom();
```

With `FillMode = StretchToFill` instead of `Cube`, the geometry uses more of the window without distortion, but its
on-screen size changes a little as you rotate. Either way, a sphere stays round.

## Color by a scalar field

`ParametricSurface3D.ColorValues` takes one value per node (Cp, pressure, temperature, vorticity...), mapped through
the colormap. The colorbar uses the same range.

```csharp
var wing = plot.Add.ParametricSurface(xs, ys, zs);   // chord × span grid
wing.ColorValues = cp;                               // double[nu, nv]
wing.Colormap = new Jet();
plot.Add.Colorbar(wing, "Cp");
```

For unstructured (triangle) meshes, use `TriSurface3D` with indices and `VertexColors`. For vector fields, start from
the [`Quiver3D`](custom-plottables.md#8-example-biotsavart-vortex-arrows-in-pixels-or-in-model-units) example.

To read values off the colorbar, turn lighting off (`IsLit = false`) or raise `Ambient`: lighting darkens tilted
faces, so a shaded color no longer matches the colorbar exactly (see [Lighting](lighting.md)).

## Panel meshes

`ShowEdges` and `EdgeLineStyle` show the discretization. Hit testing returns the quad under the mouse, with its
`(i, j)` indices in `QuadHitInfo`, which makes it easy to inspect a panel's values:

```csharp
plot.HoverChanged += (s, e) =>
{
    var quad = e.Current?.Tag as QuadHitInfo;
    if (quad != null) status.Text = $"panel ({quad.I}, {quad.J}): Cp = {cp[quad.I, quad.J]:0.000}";
};
```

## Transparent layers

Translucent surfaces (isosurfaces, wakes, domains) with `Opacity < 1` are depth-sorted every frame. Opaque surfaces
hide what is behind them from hit testing; translucent ones do not.

<img src="images/cookbook/cfd-transparent-layers.png" width="480" alt="transparent layers">

## Figures for reports

- PNG for large meshes (predictable file size).
- PDF or SVG for vector figures. With very fine meshes these files grow, because every triangle becomes objects in
  the file.

Recipes: [CFD and geometry](cookbook/cfd.md).
