[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Camera and views

Preset views, octants, orthographic (default) or perspective projection, fill the window or a cubic box.

Recipes on this page:

- [Top view (XY)](#camera-top-view)
- [Side view (XZ)](#camera-side-view)
- [Octant (azimuth and elevation)](#camera-from-below)
- [Perspective](#camera-perspective)
- [Snap the rotation to 15° steps](#camera-snap-rotation)
- [Cubic box](#camera-cube-box)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="camera-top-view"></a>

## Top view (XY)

SetView(ViewPreset.XY): looking along -Z.

<img src="../images/cookbook/camera-top-view.png" alt="Top view (XY)">

<sub>[PNG](../images/cookbook/camera-top-view.png) · source: [`AxesAndCamera.cs`](../../src/tests/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.TopView`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Add.Colorbar(surface);
plot.SetView(ViewPreset.XY);
```

<a id="camera-side-view"></a>

## Side view (XZ)

SetView(ViewPreset.XZ): the surface profile.

<img src="../images/cookbook/camera-side-view.png" alt="Side view (XZ)">

<sub>[PNG](../images/cookbook/camera-side-view.png) · source: [`AxesAndCamera.cs`](../../src/tests/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.SideView`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.SetView(ViewPreset.XZ);
```

<a id="camera-from-below"></a>

## Octant (azimuth and elevation)

Camera.Azimuth/Elevation in degrees; a negative elevation looks from below.

<img src="../images/cookbook/camera-from-below.png" alt="Octant (azimuth and elevation)">

<sub>[PNG](../images/cookbook/camera-from-below.png) · source: [`AxesAndCamera.cs`](../../src/tests/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.FromBelow`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Camera.Azimuth = 135;
plot.Camera.Elevation = -25;
```

<a id="camera-perspective"></a>

## Perspective

Camera.Orthographic = false (FieldOfView in degrees).

<img src="../images/cookbook/camera-perspective.png" alt="Perspective">

<sub>[PNG](../images/cookbook/camera-perspective.png) · source: [`AxesAndCamera.cs`](../../src/tests/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.Perspective`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Camera.Orthographic = false;
plot.Camera.FieldOfView = 40;
plot.Axes.FillMode = AxesFillMode.Cube;
```

<a id="camera-snap-rotation"></a>

## Snap the rotation to 15° steps

Camera.Snap makes mouse and touch rotation move in steps of Camera.SnapAngle, so the top view and the XZ and YZ planes are easy to land on. Try it in the demos with the right button.

<img src="../images/cookbook/camera-snap-rotation.png" alt="Snap the rotation to 15° steps">

<sub>[PNG](../images/cookbook/camera-snap-rotation.png) · source: [`AxesAndCamera.cs`](../../src/tests/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.SnapRotation`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Camera.Snap = true;
plot.Camera.SnapAngle = 15;     // degrees; any step that divides 90 reaches the axis-aligned views
plot.Camera.Azimuth = -45;      // the figure shows a snapped view
plot.Camera.Elevation = 30;
```

<a id="camera-cube-box"></a>

## Cubic box

FillMode.Cube keeps the box proportions fixed instead of stretching it to fill the window.

<img src="../images/cookbook/camera-cube-box.png" alt="Cubic box">

<sub>[PNG](../images/cookbook/camera-cube-box.png) · source: [`AxesAndCamera.cs`](../../src/tests/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.CubeBox`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Axes.FillMode = AxesFillMode.Cube;
```

---

← [Axes, ticks and grids](axes.md) · [Cookbook index](README.md) · [Lighting](lighting.md) →
