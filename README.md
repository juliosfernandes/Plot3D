# Plot3D

**Interactive 3D plots for .NET, with the API you already know from ScottPlot.**

Surfaces, meshes, point clouds, vector fields and annotated geometry: rotate, pan and zoom them on screen, and export
the exact same plot to **SVG, PNG, JPEG or PDF**. Run it in **WinForms, Avalonia, the browser (Blazor WebAssembly),
ASP.NET Core** or a plain console app.

### [▶ Try the live demo](https://juliosfernandes.github.io/Plot3D/)

Every cookbook recipe runs in your browser, on desktop or phone. You can rotate them, pinch-zoom and edit any
property in the inspector.

<table>
<tr>
<td><a href="docs/cookbook/axes.md#axes-matlab-style"><img src="docs/images/cookbook/axes-matlab-style.png" width="270" alt="MATLAB-style peaks surface"></a></td>
<td><a href="docs/cookbook/parametric.md#parametric-teapot"><img src="docs/images/cookbook/parametric-teapot.png" width="270" alt="Utah teapot"></a></td>
<td><a href="docs/cookbook/cfd.md#cfd-wing-pressure"><img src="docs/images/cookbook/cfd-wing-pressure.png" width="270" alt="Wing colored by pressure coefficient"></a></td>
</tr>
<tr>
<td><a href="docs/cookbook/custom.md#custom-biot-savart-data"><img src="docs/images/cookbook/custom-biot-savart-data.png" width="270" alt="Biot-Savart vortex quiver plot"></a></td>
<td><a href="docs/cookbook/scatter.md#scatter-lorenz"><img src="docs/images/cookbook/scatter-lorenz.png" width="270" alt="Lorenz attractor"></a></td>
<td><a href="docs/cookbook/custom.md#custom-bubbles"><img src="docs/images/cookbook/custom-bubbles.png" width="270" alt="5D bubble plot"></a></td>
</tr>
<tr>
<td><a href="docs/cookbook/cfd.md#cfd-transparent-layers"><img src="docs/images/cookbook/cfd-transparent-layers.png" width="270" alt="Transparent layers"></a></td>
<td><a href="docs/cookbook/expression.md#expression-rose"><img src="docs/images/cookbook/expression-rose.png" width="270" alt="Typed function: polar rose"></a></td>
<td><a href="docs/cookbook/trisurface.md#trisurface-scattered-measurements"><img src="docs/images/cookbook/trisurface-scattered-measurements.png" width="270" alt="Delaunay terrain from scattered points"></a></td>
</tr>
</table>

<sub>The render tests produce every figure from its recipe's code on each commit. Click a figure to see the code.</sub>

## Why Plot3D

- **Familiar API.** `plot.Add.Surface(...)`, `plot.Axes`, `plot.Legend`, `plot.Title(...)`. If you have used
  ScottPlot 5, you already know how to use it.
- **Publication-quality output.** MATLAB- and matplotlib-style axes, minor ticks and grids, colorbars, legends, and
  text on 3D planes. Vector SVG/PDF export handles transparency correctly, and surfaces that cross are split where
  they meet.
- **Exact interaction.** 1:1 pan (the point you grab stays under the cursor), zoom at the cursor or between two
  fingers, hit testing with occlusion, selection and hover. Every mouse and keyboard binding can be remapped, and your
  own responses can drag points or whole objects.
- **Animation with a video player.** Keyframes for bodies (`Transform`) and the camera, played in WinForms by
  `PlayerPlot3D` with a YouTube-like control bar: scrub, loop, speed, fullscreen, export to MP4 or GIF, and the scene
  still turns while it plays. See [Animation](docs/animation.md).
- **One plot, many targets.** The core has no dependencies and targets .NET Framework 4.6.1 and .NET Standard 2.0.
  GPU rendering uses OpenGL 3.3 / ES 3.0; vector and raster export use the software renderer.
- **Easy to extend.** A new plottable is one class deriving from `Plottable3DBase`. It gets cached geometry, every
  backend, hit testing and hover for free. Examples: a quiver plot and a 5D bubble plot.
- **Docs you can trust.** Every figure in the cookbook is rendered from the code printed next to it, on every
  commit, and compared with a reference image.

## Quick start

There are no NuGet packages yet: clone the repository and reference the projects you need (see
[Getting started](docs/getting-started.md)).

**Export a figure, no window needed** (`Plot3D` + `Plot3D.Skia`):

```csharp
using Plot3D;
using Plot3D.Skia;

var plot = new Plot();
var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3, 60, 60);
plot.Add.Colorbar(surface, "z");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Title("sin(x)·cos(y)");

plot.SaveSvg("plot.svg", 1000, 750);   // core only
plot.SavePng("plot.png", 1000, 750);   // Plot3D.Skia
plot.SavePdf("plot.pdf", 1000, 750);   // Plot3D.Skia, vector
```

**WinForms** (`Plot3D.WinForms`, OpenGL):

```csharp
var controlPlot = new ControlPlot3D { Dock = DockStyle.Fill };
Controls.Add(controlPlot);
controlPlot.Plot.Add.Function((x, y) => Math.Exp(-(x * x + y * y)), -2, 2, -2, 2, 50, 50);
```

**Avalonia** (`Plot3D.Avalonia`; OpenGL with automatic Skia fallback):

```csharp
var view = new AvaPlot3D();
view.Plot.Add.Sphere(new Coordinates3D(0, 0, 0), 1);
window.Content = view;
```

**Blazor WebAssembly** (`Plot3D.Blazor`):

```razor
<Plot3DView Plot="@plot" Style="width:100%;height:600px" />

@code {
    Plot plot = new Plot();
    protected override void OnInitialized() => plot.Add.Expression("sinc(sqrt(x^2 + y^2))", -15, 15, -15, 15, 120);
}
```

**Animation frames** (no window; same framing in every frame):

```csharp
plot.Axes.FillMode = AxesFillMode.Cube;
plot.AutoZoom();
for (int frame = 0; frame < 72; frame++)
{
    plot.Camera.Azimuth = -60 + 5 * frame;
    plot.SavePng($"frame_{frame:00}.png", 800, 600);
}
```

<img src="docs/images/headless/peaks.gif" width="440" alt="Turntable animation of the peaks surface">

## What's in the box

| Plottable | Created with | Use it for |
|---|---|---|
| `Surface3D` | `Add.Function`, `Add.Surface` | z = f(x, y) on a grid: colormaps, edges, markers, holes (NaN), transparency |
| `ExpressionSurface3D` | `Add.Expression` | z = f(x, y) typed as text (`"sinc(sqrt(x^2 + y^2))"`), editable at run time |
| `ParametricSurface3D` | `Add.ParametricSurface`, `Add.Sphere` | surfaces that fold and close: spheres, tori, wings, bodies, colored by any scalar |
| `TriSurface3D` | `Add.TriSurface` | scattered points (Delaunay) or any triangle mesh |
| `AutoPlot3D` | `Add.Auto` | plain (x, y, z) points: draws a grid surface, a Delaunay surface or a line, whichever fits |
| `Scatter3D` | `Add.Scatter`, `ScatterLine`, `ScatterPoints` | lines and pixel-sized markers, colored by a colormap |
| `Colorbar`, `Annotation`, `Text3D`, `PlaneText3D` | `Add.Colorbar`, `Add.Annotation`, `Add.Text`, `Add.PlaneText` | colorbars, titles, labels on points, text lying on planes |

Every colormap and palette from ScottPlot 5 is included: 32 colormaps (Viridis, Turbo, the cmocean set, diverging and
cyclic maps...) and 25 palettes, plus reversed and custom ones. See [Colormaps and palettes](docs/colors.md).

Any of them can be moved, rotated and scaled with its `Transform` without rebuilding the data: only a matrix changes, so
large meshes, such as an aircraft, can be animated every frame, and parts can follow a parent body. See
[Moving and rotating](docs/plottables.md#moving-and-rotating-transform).

And as examples of custom plottables: `Quiver3D` (vector fields, with arrows sized in pixels or in model units) and
`Bubble3D` (position, color and size: five dimensions per sample).

| Package | Targets | Depends on | What it adds |
|---|---|---|---|
| `Plot3D` | net461, netstandard2.0 | nothing | the plot model, every plottable, interaction, SVG export |
| `Plot3D.Skia` | net461, netstandard2.0 | SkiaSharp 2.88 | PNG, JPEG, PDF |
| `Plot3D.OpenGL` | net461, netstandard2.0 | nothing (own GL bindings) | GPU backend: OpenGL 3.3 core or ES 3.0 / WebGL2 |
| `Plot3D.WinForms` | net461 | OpenTK.GLControl 3.3 (private) | `ControlPlot3D` control |
| `Plot3D.Avalonia` | netstandard2.0 | Avalonia 11 | `AvaPlot3D` control (Windows, Linux, macOS) |
| `Plot3D.Blazor` | net8.0 | SkiaSharp.Views.Blazor | `<Plot3DView>` component and `<PlotInspector>` |

The .NET Framework projects are C# 7.3 and open in Visual Studio 2017 (including Express). The other projects are
SDK-style and build with `dotnet build`.

## Documentation

| | |
|---|---|
| [**Getting started**](docs/getting-started.md) | set up the projects, your first plot, save files, mouse and keyboard |
| [**Cookbook**](docs/cookbook/README.md) | 93 recipes with code and figure, in 17 categories |
| [Plottables](docs/plottables.md) | every built-in plottable and its properties |
| [Colormaps and palettes](docs/colors.md) | 32 colormaps and 25 palettes (the same as ScottPlot), custom and reversed colormaps |
| [Axes](docs/axes.md) | styles, ticks, grids, limits, aspect ratio, legend, colorbar |
| [Lighting](docs/lighting.md) | camera-attached or fixed light, ambient, unlit surfaces |
| [Interaction](docs/interaction.md) | mouse, keyboard and touch, exact pan and zoom, hit testing, selection, hover |
| [Headless](docs/headless.md) | console apps, batch jobs, animation frames, web services, tests |
| [Avalonia](docs/avalonia.md) · [Blazor](docs/blazor.md) | the desktop and browser controls |
| [Rendering & export](docs/rendering.md) | backends, SVG/PNG/PDF, transparency, intersections, antialiasing, text |
| [Custom plottables](docs/custom-plottables.md) | step by step, with the `Quiver3D` and `Bubble3D` examples |
| [CFD and geometry](docs/cfd.md) | preserved scale, scalar fields, panel meshes |
| [Architecture](docs/architecture.md) | how it maps to ScottPlot 5, the render pipeline, coordinates, caching |

## Cookbook

<!-- cookbook:begin -->
93 recipes in 17 categories. Click a figure to see its code.

**[Quickstart](docs/cookbook/quickstart.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-surface-from-function"><img src="docs/images/cookbook/quickstart-surface-from-function.png" width="200" alt="Surface from a function"><br><sub>Surface from a function</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-line"><img src="docs/images/cookbook/quickstart-line.png" width="200" alt="3D line"><br><sub>3D line</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-point-cloud"><img src="docs/images/cookbook/quickstart-point-cloud.png" width="200" alt="Point cloud"><br><sub>Point cloud</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-combined"><img src="docs/images/cookbook/quickstart-combined.png" width="200" alt="Several plottables, labels and a legend"><br><sub>Several plottables, labels and a legend</sub></a></td></tr>
</table>

**[Surfaces z = f(x, y)](docs/cookbook/surfaces.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-colormap"><img src="docs/images/cookbook/surfaces-colormap.png" width="200" alt="Colormap"><br><sub>Colormap</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-jet-with-edges"><img src="docs/images/cookbook/surfaces-jet-with-edges.png" width="200" alt="Jet with edges"><br><sub>Jet with edges</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-solid-color"><img src="docs/images/cookbook/surfaces-solid-color.png" width="200" alt="Solid color"><br><sub>Solid color</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-explicit-grid"><img src="docs/images/cookbook/surfaces-explicit-grid.png" width="200" alt="Explicit grid"><br><sub>Explicit grid</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-markers"><img src="docs/images/cookbook/surfaces-markers.png" width="200" alt="Markers on the nodes"><br><sub>Markers on the nodes</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-transparency"><img src="docs/images/cookbook/surfaces-transparency.png" width="200" alt="Transparency"><br><sub>Transparency</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-colormap-range"><img src="docs/images/cookbook/surfaces-colormap-range.png" width="200" alt="Fixed colormap range"><br><sub>Fixed colormap range</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-holes"><img src="docs/images/cookbook/surfaces-holes.png" width="200" alt="Holes with NaN"><br><sub>Holes with NaN</sub></a></td></tr>
</table>

**[Parametric surfaces](docs/cookbook/parametric.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-sphere"><img src="docs/images/cookbook/parametric-sphere.png" width="200" alt="Sphere"><br><sub>Sphere</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-torus"><img src="docs/images/cookbook/parametric-torus.png" width="200" alt="Torus"><br><sub>Torus</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-mobius"><img src="docs/images/cookbook/parametric-mobius.png" width="200" alt="Möbius strip"><br><sub>Möbius strip</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-color-values"><img src="docs/images/cookbook/parametric-color-values.png" width="200" alt="Color by a scalar"><br><sub>Color by a scalar</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-teapot"><img src="docs/images/cookbook/parametric-teapot.png" width="200" alt="Utah teapot"><br><sub>Utah teapot</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-vase"><img src="docs/images/cookbook/parametric-vase.png" width="200" alt="Vase (surface of revolution with Shapes.Revolve)"><br><sub>Vase (surface of revolution with Shapes.Revolve)</sub></a></td></tr>
</table>

**[Triangle meshes](docs/cookbook/trisurface.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/trisurface.md#trisurface-scattered-measurements"><img src="docs/images/cookbook/trisurface-scattered-measurements.png" width="200" alt="Scattered measurements + Delaunay"><br><sub>Scattered measurements + Delaunay</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/trisurface.md#trisurface-explicit-triangles"><img src="docs/images/cookbook/trisurface-explicit-triangles.png" width="200" alt="Explicit triangles"><br><sub>Explicit triangles</sub></a></td></tr>
</table>

**[Points and lines](docs/cookbook/scatter.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/scatter.md#scatter-marker-shapes"><img src="docs/images/cookbook/scatter-marker-shapes.png" width="200" alt="Marker shapes"><br><sub>Marker shapes</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/scatter.md#scatter-lorenz"><img src="docs/images/cookbook/scatter-lorenz.png" width="200" alt="Line colored by time: the Lorenz attractor"><br><sub>Line colored by time: the Lorenz attractor</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/scatter.md#scatter-two-clusters"><img src="docs/images/cookbook/scatter-two-clusters.png" width="200" alt="Two clouds with a legend"><br><sub>Two clouds with a legend</sub></a></td></tr>
</table>

**[Points: grid, Delaunay or line](docs/cookbook/auto.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/auto.md#auto-grid"><img src="docs/images/cookbook/auto-grid.png" width="200" alt="Points that form a grid"><br><sub>Points that form a grid</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/auto.md#auto-scattered"><img src="docs/images/cookbook/auto-scattered.png" width="200" alt="Scattered measurements"><br><sub>Scattered measurements</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/auto.md#auto-incomplete-grid"><img src="docs/images/cookbook/auto-incomplete-grid.png" width="200" alt="A grid with missing points"><br><sub>A grid with missing points</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/auto.md#auto-trajectory"><img src="docs/images/cookbook/auto-trajectory.png" width="200" alt="A trajectory"><br><sub>A trajectory</sub></a></td></tr>
</table>

**[Axes, ticks and grids](docs/cookbook/axes.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-matlab-style"><img src="docs/images/cookbook/axes-matlab-style.png" width="200" alt="MATLAB style"><br><sub>MATLAB style</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-matplotlib-style"><img src="docs/images/cookbook/axes-matplotlib-style.png" width="200" alt="matplotlib style"><br><sub>matplotlib style</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-minor-ticks-and-grid"><img src="docs/images/cookbook/axes-minor-ticks-and-grid.png" width="200" alt="Minor ticks and minor grid"><br><sub>Minor ticks and minor grid</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-ticks-in-dashed-grid"><img src="docs/images/cookbook/axes-ticks-in-dashed-grid.png" width="200" alt="Long inward ticks, dashed grid"><br><sub>Long inward ticks, dashed grid</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-full-box"><img src="docs/images/cookbook/axes-full-box.png" width="200" alt="Full box, ticks on both sides"><br><sub>Full box, ticks on both sides</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-selective-grid"><img src="docs/images/cookbook/axes-selective-grid.png" width="200" alt="Grid on some axes only"><br><sub>Grid on some axes only</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-limits-and-labels"><img src="docs/images/cookbook/axes-limits-and-labels.png" width="200" alt="Limits and labels"><br><sub>Limits and labels</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-equal-scale"><img src="docs/images/cookbook/axes-equal-scale.png" width="200" alt="Equal scale"><br><sub>Equal scale</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-frameless"><img src="docs/images/cookbook/axes-frameless.png" width="200" alt="No axes"><br><sub>No axes</sub></a></td></tr>
</table>

**[Camera and views](docs/cookbook/camera.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-top-view"><img src="docs/images/cookbook/camera-top-view.png" width="200" alt="Top view (XY)"><br><sub>Top view (XY)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-side-view"><img src="docs/images/cookbook/camera-side-view.png" width="200" alt="Side view (XZ)"><br><sub>Side view (XZ)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-from-below"><img src="docs/images/cookbook/camera-from-below.png" width="200" alt="Octant (azimuth and elevation)"><br><sub>Octant (azimuth and elevation)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-perspective"><img src="docs/images/cookbook/camera-perspective.png" width="200" alt="Perspective"><br><sub>Perspective</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-snap-rotation"><img src="docs/images/cookbook/camera-snap-rotation.png" width="200" alt="Snap the rotation to 15° steps"><br><sub>Snap the rotation to 15° steps</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-cube-box"><img src="docs/images/cookbook/camera-cube-box.png" width="200" alt="Cubic box"><br><sub>Cubic box</sub></a></td></tr>
</table>

**[Lighting](docs/cookbook/lighting.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-default"><img src="docs/images/cookbook/lighting-default.png" width="200" alt="Default light (camlight right)"><br><sub>Default light (camlight right)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-headlight"><img src="docs/images/cookbook/lighting-headlight.png" width="200" alt="Headlight"><br><sub>Headlight</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-grazing"><img src="docs/images/cookbook/lighting-grazing.png" width="200" alt="Grazing light"><br><sub>Grazing light</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-fixed-in-scene"><img src="docs/images/cookbook/lighting-fixed-in-scene.png" width="200" alt="Light fixed in the scene"><br><sub>Light fixed in the scene</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-ambient"><img src="docs/images/cookbook/lighting-ambient.png" width="200" alt="Ambient light"><br><sub>Ambient light</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-unlit"><img src="docs/images/cookbook/lighting-unlit.png" width="200" alt="Unlit"><br><sub>Unlit</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-colormap-lit-vs-unlit"><img src="docs/images/cookbook/lighting-colormap-lit-vs-unlit.png" width="200" alt="Colormap with and without light"><br><sub>Colormap with and without light</sub></a></td></tr>
</table>

**[Text](docs/cookbook/text.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/text.md#text-annotations"><img src="docs/images/cookbook/text-annotations.png" width="200" alt="Title and corner annotations"><br><sub>Title and corner annotations</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/text.md#text-point-labels"><img src="docs/images/cookbook/text-point-labels.png" width="200" alt="Labels on 3D points"><br><sub>Labels on 3D points</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/text.md#text-plane-text"><img src="docs/images/cookbook/text-plane-text.png" width="200" alt="Text on 3D planes"><br><sub>Text on 3D planes</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/text.md#text-multi-line"><img src="docs/images/cookbook/text-multi-line.png" width="200" alt="Multi-line text"><br><sub>Multi-line text</sub></a></td></tr>
</table>

**[Legend and colorbar](docs/cookbook/legend-colorbar.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/legend-colorbar.md#legend-colorbar-legend"><img src="docs/images/cookbook/legend-colorbar-legend.png" width="200" alt="Legend"><br><sub>Legend</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/legend-colorbar.md#legend-colorbar-colorbar"><img src="docs/images/cookbook/legend-colorbar-colorbar.png" width="200" alt="Colorbar with a title"><br><sub>Colorbar with a title</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/legend-colorbar.md#legend-colorbar-colorbar-for-line"><img src="docs/images/cookbook/legend-colorbar-colorbar-for-line.png" width="200" alt="Colorbar for a line"><br><sub>Colorbar for a line</sub></a></td></tr>
</table>

**[Colormaps and palettes](docs/cookbook/colors.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/colors.md#colors-sequential"><img src="docs/images/cookbook/colors-sequential.png" width="200" alt="Sequential colormaps"><br><sub>Sequential colormaps</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/colors.md#colors-diverging-and-others"><img src="docs/images/cookbook/colors-diverging-and-others.png" width="200" alt="Diverging, cyclic and rainbow colormaps"><br><sub>Diverging, cyclic and rainbow colormaps</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/colors.md#colors-diverging"><img src="docs/images/cookbook/colors-diverging.png" width="200" alt="Diverging colormap with a centered range"><br><sub>Diverging colormap with a centered range</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/colors.md#colors-reversed-colormap"><img src="docs/images/cookbook/colors-reversed-colormap.png" width="200" alt="Reversed colormap"><br><sub>Reversed colormap</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/colors.md#colors-custom-stepped"><img src="docs/images/cookbook/colors-custom-stepped.png" width="200" alt="Custom colormap with hard steps"><br><sub>Custom colormap with hard steps</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/colors.md#colors-all-palettes"><img src="docs/images/cookbook/colors-all-palettes.png" width="200" alt="Palettes"><br><sub>Palettes</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/colors.md#colors-using-apalette"><img src="docs/images/cookbook/colors-using-apalette.png" width="200" alt="Choosing the palette of new plottables"><br><sub>Choosing the palette of new plottables</sub></a></td></tr>
</table>

**[Custom plottables](docs/cookbook/custom.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-vortex-quiver"><img src="docs/images/cookbook/custom-vortex-quiver.png" width="200" alt="Quiver3D: velocity field of a vortex"><br><sub>Quiver3D: velocity field of a vortex</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-biot-savart-pixels"><img src="docs/images/cookbook/custom-biot-savart-pixels.png" width="200" alt="Biot–Savart vortex: arrows in pixels"><br><sub>Biot–Savart vortex: arrows in pixels</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-biot-savart-data"><img src="docs/images/cookbook/custom-biot-savart-data.png" width="200" alt="Biot–Savart vortex: arrows in model units"><br><sub>Biot–Savart vortex: arrows in model units</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-bubbles"><img src="docs/images/cookbook/custom-bubbles.png" width="200" alt="5D bubbles: x, y, z, color and size"><br><sub>5D bubbles: x, y, z, color and size</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-biot-savart-pixels-by-magnitude"><img src="docs/images/cookbook/custom-biot-savart-pixels-by-magnitude.png" width="200" alt="Biot–Savart vortex: pixels proportional to |u|"><br><sub>Biot–Savart vortex: pixels proportional to |u|</sub></a></td></tr>
</table>

**[Mouse and keyboard](docs/cookbook/interaction.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/interaction.md#interaction-left-button-rotates"><img src="docs/images/cookbook/interaction-left-button-rotates.png" width="200" alt="Rotate with the left button"><br><sub>Rotate with the left button</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/interaction.md#interaction-click-to-select"><img src="docs/images/cookbook/interaction-click-to-select.png" width="200" alt="Click to select"><br><sub>Click to select</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/interaction.md#interaction-lock-rotation"><img src="docs/images/cookbook/interaction-lock-rotation.png" width="200" alt="Lock the rotation"><br><sub>Lock the rotation</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/interaction.md#interaction-xyprobe"><img src="docs/images/cookbook/interaction-xyprobe.png" width="200" alt="Probe the surface from the XY plane"><br><sub>Probe the surface from the XY plane</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/interaction.md#interaction-click-to-mark"><img src="docs/images/cookbook/interaction-click-to-mark.png" width="200" alt="Your own response: click to mark a point"><br><sub>Your own response: click to mark a point</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/interaction.md#interaction-vertex-z"><img src="docs/images/cookbook/interaction-vertex-z.png" width="200" alt="Drag a vertex up and down"><br><sub>Drag a vertex up and down</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/interaction.md#interaction-move-objects"><img src="docs/images/cookbook/interaction-move-objects.png" width="200" alt="Move objects"><br><sub>Move objects</sub></a></td></tr>
</table>

**[CFD and geometry](docs/cookbook/cfd.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/cfd.md#cfd-wing-pressure"><img src="docs/images/cookbook/cfd-wing-pressure.png" width="200" alt="NACA 0012 wing with Cp"><br><sub>NACA 0012 wing with Cp</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/cfd.md#cfd-panel-body"><img src="docs/images/cookbook/cfd-panel-body.png" width="200" alt="Body with a panel mesh"><br><sub>Body with a panel mesh</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/cfd.md#cfd-transparent-layers"><img src="docs/images/cookbook/cfd-transparent-layers.png" width="200" alt="Transparent layers"><br><sub>Transparent layers</sub></a></td></tr>
</table>

**[Moving and rotating](docs/cookbook/transform.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/transform.md#transform-roll-pitch-yaw"><img src="docs/images/cookbook/transform-roll-pitch-yaw.png" width="200" alt="Roll, pitch and yaw"><br><sub>Roll, pitch and yaw</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/transform.md#transform-parts"><img src="docs/images/cookbook/transform-parts.png" width="200" alt="Parts that move with the body"><br><sub>Parts that move with the body</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/transform.md#transform-trajectory"><img src="docs/images/cookbook/transform-trajectory.png" width="200" alt="Poses along a trajectory"><br><sub>Poses along a trajectory</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/transform.md#transform-exaggerated-height"><img src="docs/images/cookbook/transform-exaggerated-height.png" width="200" alt="Exaggerated height, true-shaped aircraft"><br><sub>Exaggerated height, true-shaped aircraft</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/transform.md#transform-player"><img src="docs/images/cookbook/transform-player.png" width="200" alt="Animation player"><br><sub>Animation player</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/transform.md#transform-player-menu"><img src="docs/images/cookbook/transform-player-menu.png" width="200" alt="Player settings menu"><br><sub>Player settings menu</sub></a></td></tr>
</table>

**[Typed functions](docs/cookbook/expression.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-sombrero"><img src="docs/images/cookbook/expression-sombrero.png" width="200" alt="Sombrero"><br><sub>Sombrero</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-interference"><img src="docs/images/cookbook/expression-interference.png" width="200" alt="Two-source interference"><br><sub>Two-source interference</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-spiral"><img src="docs/images/cookbook/expression-spiral.png" width="200" alt="Three-armed spiral"><br><sub>Three-armed spiral</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-ackley"><img src="docs/images/cookbook/expression-ackley.png" width="200" alt="Ackley function"><br><sub>Ackley function</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-rastrigin"><img src="docs/images/cookbook/expression-rastrigin.png" width="200" alt="Rastrigin function"><br><sub>Rastrigin function</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-himmelblau"><img src="docs/images/cookbook/expression-himmelblau.png" width="200" alt="Himmelblau function"><br><sub>Himmelblau function</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-monkey-saddle"><img src="docs/images/cookbook/expression-monkey-saddle.png" width="200" alt="Monkey saddle"><br><sub>Monkey saddle</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-rose"><img src="docs/images/cookbook/expression-rose.png" width="200" alt="Polar rose"><br><sub>Polar rose</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-dunes"><img src="docs/images/cookbook/expression-dunes.png" width="200" alt="Dunes (creases with abs)"><br><sub>Dunes (creases with abs)</sub></a></td></tr>
</table>

<!-- cookbook:end -->

## Repository layout

```
src/Plot3D.sln                   solution (VS2017+): the library, the WinForms demo, examples and tests
src/Plot3D                       core: Plot, plottables, axes, render actions, interaction, SVG (no dependencies)
src/Plot3D.Skia                  PNG / JPEG / PDF with SkiaSharp
src/Plot3D.OpenGL                GPU backend (OpenGL 3.3 core / ES 3.0), window-independent
src/Plot3D.WinForms              ControlPlot3D control
src/Plot3D.Avalonia              AvaPlot3D control
src/Plot3D.Blazor                <Plot3DView> and <PlotInspector> components
src/tests/Plot3D.Examples        cookbook recipes, Quiver3D, Bubble3D, Utah teapot
src/tests/Plot3D.Demo            WinForms demo; Plot3D.Avalonia.Demo and Plot3D.Blazor.Demo for the other UIs
src/tests/Plot3D.WebDemo         ASP.NET Core server rendering any recipe as SVG/PNG/PDF (Dockerfile included)
src/tests/Plot3D.RenderTests     render tests (they produce the docs figures); GLTests and AvaloniaTests likewise
src/tests/baseline               reference images the tests compare against
tools/                           docs generator, project generator, image comparison, font atlas generator
```

## Building and contributing

- **Visual Studio 2017+**: open `src/Plot3D.sln` and run `Plot3D.Demo`.
- **dotnet CLI** (any OS): `dotnet run --project src/tests/Plot3D.Avalonia.Demo` or
  `dotnet run --project src/tests/Plot3D.Blazor.Demo`.
- **Docs**: recipes live in [`src/tests/Plot3D.Examples/Cookbook`](src/tests/Plot3D.Examples/Cookbook). The render
  tests save the figures and `python tools/make_docs.py render-output` rebuilds the cookbook pages and the gallery
  above.
- If you add `.cs` files to a .NET Framework project, `python tools/gen_csproj.py` regenerates the VS2017 project
  files.

CI (GitHub Actions) builds everything on Windows and Linux on every push. It runs the render, OpenGL, Avalonia and
browser tests, and compares every figure with its reference. Pushes to `main` also deploy the web demo.

Issues and pull requests are welcome.

## Credits

Plot3D's design follows [ScottPlot](https://scottplot.net) 5. Text uses Liberation Sans (SIL Open Font License,
see `src/Plot3D.Skia/LiberationSans-LICENSE.txt`). The Utah teapot data is by Martin Newell (1975).
