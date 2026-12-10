[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Moving and rotating

Transform places a plottable on the axes without touching its data: rotation, translation, scale and a pivot. Only a matrix changes, so large meshes can be moved every frame; parents make parts move with a body.

Recipes on this page:

- [Roll, pitch and yaw](#transform-roll-pitch-yaw)
- [Parts that move with the body](#transform-parts)
- [Poses along a trajectory](#transform-trajectory)
- [Exaggerated height, true-shaped aircraft](#transform-exaggerated-height)
- [Animation player](#transform-player)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="transform-roll-pitch-yaw"></a>

## Roll, pitch and yaw

The same aircraft twice: in gray as its data is, in color with one Transform shared by every part (roll 30°, pitch −15°, yaw 35° about its center of gravity). The data is never rebuilt.

<img src="../images/cookbook/transform-roll-pitch-yaw.png" alt="Roll, pitch and yaw">

<sub>[PNG](../images/cookbook/transform-roll-pitch-yaw.png) · source: [`Transforms.cs`](../../src/tests/Plot3D.Examples/Cookbook/Transforms.cs) → `Transforms.RollPitchYaw`</sub>

```cs
AddAircraft(plot, new Transform3D(), Colors.Gray, 0.25f);

var attitude = new Transform3D { Pivot = new Coordinates3D(0, 0, 0) };   // center of gravity
attitude.SetRotation(30, -15, 35);   // degrees about X, Y, Z (positive pitch lowers the nose)
AddAircraft(plot, attitude, new Color(31, 119, 180), 1f);

Frame(plot, 2.6);
```

<a id="transform-parts"></a>

## Parts that move with the body

The elevator has its own Transform, a rotation about its hinge, whose Parent is the aircraft's: turning the aircraft carries the deflected elevator along.

<img src="../images/cookbook/transform-parts.png" alt="Parts that move with the body">

<sub>[PNG](../images/cookbook/transform-parts.png) · source: [`Transforms.cs`](../../src/tests/Plot3D.Examples/Cookbook/Transforms.cs) → `Transforms.Parts`</sub>

```cs
var body = new Transform3D();
body.SetRotation(20, -10, 30);
List<ParametricSurface3D> parts = AddAircraft(plot, body, new Color(31, 119, 180), 1f);

ParametricSurface3D elevator = parts[parts.Count - 1];
elevator.SolidColor = new Color(255, 127, 14);
elevator.Transform = new Transform3D
{
    Parent = body,
    Pivot = new Coordinates3D(-1.45, 0, 0),   // hinge line, along Y
};
elevator.Transform.SetRotation(0, 25, 0);   // trailing edge (towards −X) up

Frame(plot, 2.6);
```

<a id="transform-trajectory"></a>

## Poses along a trajectory

Six copies of the aircraft along a climbing turn: each Transform sets the position (Translation), the heading, the bank and the climb angle. In an animation, change one Transform and call Refresh on every frame.

<img src="../images/cookbook/transform-trajectory.png" alt="Poses along a trajectory">

<sub>[PNG](../images/cookbook/transform-trajectory.png) · source: [`Transforms.cs`](../../src/tests/Plot3D.Examples/Cookbook/Transforms.cs) → `Transforms.Trajectory`</sub>

```cs
ClimbingTurn(plot, false);
plot.Axes.SetLimits(-7, 7, -1.5, 12.5, -2, 6);
```

<a id="transform-exaggerated-height"></a>

## Exaggerated height, true-shaped aircraft

AxisScale (1, 1, 3) stretches Z three times to show a gentle climb; with IgnoreAxisScale the aircraft keep their real proportions, whatever their attitude.

<img src="../images/cookbook/transform-exaggerated-height.png" alt="Exaggerated height, true-shaped aircraft">

<sub>[PNG](../images/cookbook/transform-exaggerated-height.png) · source: [`Transforms.cs`](../../src/tests/Plot3D.Examples/Cookbook/Transforms.cs) → `Transforms.ExaggeratedHeight`</sub>

```cs
ClimbingTurn(plot, true);
plot.Axes.AxisScale = new Vector3(1, 1, 3);   // one unit of Z is three times as long
plot.Axes.SetLimits(-7, 7, -1.5, 12.5, -0.5, 4.5);
```

<a id="transform-player"></a>

## Animation player

Animation keyframes for the aircraft and the camera, played by AnimationPlayer with a YouTube-like control bar (PlayerOverlay). In WinForms, PlayerPlot3D does all of this: plays, scrubs, exports GIF/MP4 and goes fullscreen; pan, rotate and zoom keep working while it plays.

<img src="../images/cookbook/transform-player.png" alt="Animation player">

<sub>[PNG](../images/cookbook/transform-player.png) · source: [`Transforms.cs`](../../src/tests/Plot3D.Examples/Cookbook/Transforms.cs) → `Transforms.Player`</sub>

```cs
Plot3D.Animations.Animation animation = Plot3D.Examples.SampleAnimations.AircraftFlight(plot);
var player = new Plot3D.Animations.AnimationPlayer(plot, animation);
plot.PlottableList.Add(new Plot3D.Animations.PlayerOverlay(player));   // drawn last, over the scene
player.Seek(9);   // paused at 0:09: the bar stays visible

// WinForms: playerPlot3D.Load(animation) instead (it adds the overlay, the input and the clock)
```

---

← [CFD and geometry](cfd.md) · [Cookbook index](README.md) · [Typed functions](expression.md) →
