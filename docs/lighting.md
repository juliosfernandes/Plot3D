[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · **Lighting** · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Lighting

Surfaces (`Surface3D`, `ExpressionSurface3D`, `ParametricSurface3D`, `TriSurface3D`) are lit by **one directional
light** shared by the whole plot: `plot.Lighting`. Lines, markers, text, axes and the colorbar are not lit.

<table><tr>
<td><img src="images/cookbook/lighting-default.png" width="380" alt="default light"><br><sub>default light (camlight right)</sub></td>
<td><img src="images/cookbook/lighting-headlight.png" width="380" alt="headlight"><br><sub>headlight</sub></td>
</tr></table>

## The model

For each point on a surface, with normal **n** turned toward the camera and light direction **L**:

```
final color = color × (Ambient + (1 − Ambient) · max(0, n · L))
```

- **Diffuse (Lambert), two-sided.** The normal is flipped to face the viewer before shading. The back of an open
  surface (a sheet, a Möbius strip) is lit like the front, and the side of a closed body that faces away from a
  fixed light falls smoothly into shadow.
- **Ambient** (per surface, default 0.35) is the share of light that does not depend on orientation. 0 makes faces
  turned away from the light black; 1 removes shading altogether.
- There is no specular highlight or attenuation, so colormap colors stay recognizable.
- Alpha (transparency) is not affected by light.

| Backend | Where light is computed |
|---|---|
| OpenGL | per pixel (fragment shader), from interpolated normals |
| SVG / Skia / PDF | per vertex (Gouraud) and interpolated across the triangle; coarse meshes look more faceted |

Plottables compute normals from the mesh at each node and carry them into the axes box with `Axes.NormalScale`, so
they stay correct when X, Y and Z have different scales.

## Light attached to the camera (default)

```csharp
plot.Lighting.Mode = LightMode.CameraRelative;   // default
plot.Lighting.AzimuthOffset = 30;                // degrees right of the view direction
plot.Lighting.ElevationOffset = 30;              // degrees above it
```

This is MATLAB's `camlight right`: the light comes from above and slightly to the right of the viewer, and follows the
camera. As you rotate, the faces turned toward you stay well lit. With `0` and `0`, the light comes straight from the
camera (a headlight): everything facing you is bright and relief shows less. Large angles (grazing light) bring out
detail on nearly flat surfaces.

<img src="images/cookbook/lighting-grazing.png" width="480" alt="grazing light">

## Light fixed in the scene

```csharp
plot.Lighting.SetFixed(azimuthDeg: 0, elevationDeg: 20);   // light from +x, 20° above the XY plane
// or: plot.Lighting.Mode = LightMode.Fixed; plot.Lighting.Direction = new Vector3(1, 0, 0.36f);
```

The light stays put relative to the data (like MATLAB's `light('Position', ...)`). When you rotate the camera, the
lit side stays the same and the on-screen shading changes. `Direction` is given in axes-box coordinates.

<img src="images/cookbook/lighting-fixed-in-scene.png" width="480" alt="light fixed in the scene">

## Ambient light and unlit surfaces

```csharp
surface.Ambient = 0.1f;    // strong shadows
surface.Ambient = 0.8f;    // almost no shading
surface.IsLit = false;     // no lighting: colors are exactly the colormap's
```

<table><tr>
<td><img src="images/cookbook/lighting-ambient.png" width="380" alt="ambient"><br><sub>Ambient 0.1 and 0.8</sub></td>
<td><img src="images/cookbook/lighting-colormap-lit-vs-unlit.png" width="380" alt="lit vs unlit"><br><sub>colormap with and without light</sub></td>
</tr></table>

Lighting darkens tilted faces, so an on-screen color may not match the same value on the colorbar. To read values
(pressure or temperature maps), use `IsLit = false` or a high `Ambient`; to perceive shape, keep the light on.

<img src="images/cookbook/lighting-unlit.png" width="480" alt="unlit">

## Custom plottables

To light your own plottable's geometry, supply normals in the `MeshData` and pass the scene's light and view
directions in the `DrawStyle`:

```csharp
mesh.Set(positions, colors, normals, indices);
rp.Graphics.Draw(mesh, PrimitiveKind.Triangles, Axes.DataToClip, new DrawStyle
{
    Lit = true,
    NormalScale = Axes.NormalScale,             // data normals → axes box
    LightDirection = Axes.Scene.LightDirection, // from plot.Lighting
    ViewDirection = Axes.Scene.ViewDirection,   // two-sided lighting faces normals toward the camera
    Ambient = 0.35f,
});
```

Recipes: [Lighting](cookbook/lighting.md).
