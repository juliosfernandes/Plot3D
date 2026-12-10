[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · **Axes** · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Axes, ticks, grids, legend and colorbar

Everything about the axes box is configured through `plot.Axes`: `XAxis`, `YAxis` and `ZAxis` hold the range, label,
ticks and style, and `DefaultGrid` controls the panes, grids and box.

## Built-in styles

```csharp
plot.Axes.ApplyStyle(AxesStyle.Matlab);       // outward ticks, a box on the back planes, no panes
plot.Axes.ApplyStyle(AxesStyle.Matplotlib);   // gray panes on the back planes (mplot3d)
```

<table><tr>
<td><img src="images/cookbook/axes-matlab-style.png" width="380" alt="MATLAB style"><br><sub>MATLAB</sub></td>
<td><img src="images/cookbook/axes-matplotlib-style.png" width="380" alt="matplotlib style"><br><sub>matplotlib</sub></td>
</tr></table>

## Ticks

The options follow MATLAB's properties (`TickDir`, `TickLength`, `XMinorTick`):

| Property (`IAxis3D`) | Default | Effect |
|---|---|---|
| `TickDirection` | `Out` | `In`, `Out`, `Both` or `None` |
| `TickLength` | 0.025 | a fraction of the longest on-screen axis (as in MATLAB) |
| `ShowMinorTicks` | `false` | minor ticks (4 or 5 divisions, automatic) |
| `MinorTickLengthRatio` | 0.5 | minor tick length relative to major ticks |
| `TickLabelPadding` | 4 px | gap between the tick tip and the number |
| `LabelPadding` | 8 px | gap between the numbers and the axis title |
| `TickGenerator` | `NumericAutomatic` | replace it for your own positions and labels |

As in MATLAB, ticks leave the axis edge toward the neighboring axis that is most horizontal on screen. The numbers sit
beyond the tick tips, aligned along that direction, and the title sits beyond the numbers (rotated for Z).

<table><tr>
<td><img src="images/cookbook/axes-minor-ticks-and-grid.png" width="250" alt="minor ticks"><br><sub>minor ticks and grid</sub></td>
<td><img src="images/cookbook/axes-ticks-in-dashed-grid.png" width="250" alt="inward ticks"><br><sub>inward ticks, dashed grid</sub></td>
<td><img src="images/cookbook/axes-full-box.png" width="250" alt="full box"><br><sub>ticks on both sides, full box</sub></td>
</tr></table>

## Grids and box

| Property (`DefaultGrid3D`) | Effect |
|---|---|
| `XMajor`, `YMajor`, `ZMajor` | major grid per axis (MATLAB `XGrid`) |
| `XMinor`, `YMinor`, `ZMinor` / `SetMinor(bool)` | minor grid per axis (MATLAB `XMinorGrid`) |
| `MajorLineStyle`, `MinorLineStyle` | color, width and `Pattern` (`Solid`, `Dashed`, `Dotted`, `DashDot`) |
| `BoxStyle` | `None`, `Back` (edges of the back planes) or `Full` |
| `ShowPanes`, `PaneFillColor` | background panes (matplotlib) |

<img src="images/cookbook/axes-selective-grid.png" width="380" alt="selective grid">

## Limits and autoscale

```csharp
plot.Axes.SetLimits(xMin, xMax, yMin, yMax, zMin, zMax);
plot.Axes.SetLimitsZ(-10, 10);   // autoscale no longer changes Z
plot.Axes.AutoScale();           // fit the data (with a fractional margin)
plot.AutoZoom();                 // reframe the camera on the box
```

Adding plottables that have no data limits (colorbars, annotations) does not reset limits you have set.

## Aspect ratio: fill the window, cubic box, equal scale

| Option | Effect |
|---|---|
| `FillMode = StretchToFill` (default) | the projected box is stretched to fill the plot area, as in MATLAB |
| `MaxStretch` (default 1.8) | caps how much StretchToFill may distort the box, so tall or wide windows (phones) keep sensible proportions |
| `FillMode = Cube` | the box keeps its proportions (`BoxAspect`); the framing does not change as you rotate |
| `EqualScale = true` | one data unit has the same length in X, Y and Z (MATLAB `axis equal`); works in both modes |
| `AxisScale` (with EqualScale) | stretches each axis by a factor: `new Vector3(1, 1, 2)` makes a unit of Z twice as long as a unit of X or Y (vertical exaggeration) |
| `PlotAreaPadding` | margins (pixels) around the plot area |
| `Frameless()` | hides axes and grids and trims the margins |

<table><tr>
<td><img src="images/cookbook/camera-cube-box.png" width="250" alt="cube"><br><sub>Cube</sub></td>
<td><img src="images/cookbook/axes-equal-scale.png" width="250" alt="equal scale"><br><sub>EqualScale</sub></td>
<td><img src="images/cookbook/axes-frameless.png" width="250" alt="frameless"><br><sub>Frameless</sub></td>
</tr></table>

With `AxisScale`, a body placed in the scene (an aircraft on an exaggerated trajectory) would be stretched too. Set
`IgnoreAxisScale = true` on its plottables to keep their true proportions; see
[Moving and rotating](plottables.md#moving-and-rotating-transform).

## Legend

```csharp
surface.LegendText = "Measurement";
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
```

The entries come from each plottable's `LegendItems` (`LegendText` on the built-in ones).

## Colorbar

```csharp
var surface = plot.Add.Function(f, -3, 3, -3, 3);
var colorbar = plot.Add.Colorbar(surface, "Pressure [kPa]");
colorbar.BarWidth = 16;
```

The colorbar uses the source's colormap and color range (`IHasColorAxis`), is as tall as the plot area and reserves
room on the right. See [Colormaps and palettes](colors.md) to choose the colormap.

<table><tr>
<td><img src="images/cookbook/legend-colorbar-legend.png" width="380" alt="legend"></td>
<td><img src="images/cookbook/legend-colorbar-colorbar.png" width="380" alt="colorbar"></td>
</tr></table>

More examples: [axes cookbook](cookbook/axes.md), [legend and colorbar](cookbook/legend-colorbar.md),
[camera and views](cookbook/camera.md).
