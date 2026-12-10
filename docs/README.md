**Home** · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Animation](animation.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Plot3D documentation

Plot3D is a C# library for interactive 3D plots with a ScottPlot-style API (`var plot = new Plot();`,
`plot.Add.Surface(...)`). The same plot draws on screen and exports to **SVG**, **PNG**, **JPEG** and **PDF**, from
WinForms, Avalonia, the browser or a console app.

**[Open the live demo](https://juliosfernandes.github.io/Plot3D/)** to try every recipe in your browser.

<table>
<tr>
<td><a href="cookbook/axes.md#axes-matlab-style"><img src="images/cookbook/axes-matlab-style.png" width="270" alt="MATLAB-style surface"></a></td>
<td><a href="cookbook/parametric.md#parametric-teapot"><img src="images/cookbook/parametric-teapot.png" width="270" alt="Utah teapot"></a></td>
<td><a href="cookbook/cfd.md#cfd-wing-pressure"><img src="images/cookbook/cfd-wing-pressure.png" width="270" alt="Wing pressure"></a></td>
</tr>
<tr>
<td><a href="cookbook/custom.md#custom-vortex-quiver"><img src="images/cookbook/custom-vortex-quiver.png" width="270" alt="Vortex quiver"></a></td>
<td><a href="cookbook/scatter.md#scatter-lorenz"><img src="images/cookbook/scatter-lorenz.png" width="270" alt="Lorenz attractor"></a></td>
<td><a href="cookbook/trisurface.md#trisurface-scattered-measurements"><img src="images/cookbook/trisurface-scattered-measurements.png" width="270" alt="Delaunay terrain"></a></td>
</tr>
</table>

## Where to start

| Page | What you will find |
|---|---|
| [Getting started](getting-started.md) | Requirements, which projects to reference, the WinForms control, your first plot, saving files |
| [Cookbook](cookbook/README.md) | Recipes with code and figure: surfaces, parametric surfaces, meshes, points, axes, camera, lighting, text, legend, custom plottables, CFD, typed functions |
| [Plottables](plottables.md) | The built-in plottables and their properties |
| [Colormaps and palettes](colors.md) | The 32 colormaps and 25 palettes, how to choose one, reversed and custom colormaps |
| [Axes](axes.md) | MATLAB/matplotlib styles, ticks, grids, box, limits, autoscale, equal scale, fill modes, colorbar, legend |
| [Lighting](lighting.md) | Camera-attached or fixed light, ambient light, unlit surfaces, how each backend shades |
| [Interaction](interaction.md) | Mouse, keyboard and touch, exact pan and zoom, hit testing with occlusion, selection, hover, custom responses |
| [Animation](animation.md) | Keyframes for bodies and camera, the WinForms video player (`PlayerPlot3D`), export to MP4 and GIF |
| [Headless](headless.md) | Console apps, batch jobs, animation frames, web services and tests, with no window |
| [Avalonia](avalonia.md) | The `AvaPlot3D` control for Windows, Linux and macOS |
| [Blazor](blazor.md) | The `<Plot3DView>` component and the property inspector, in the browser |
| [Rendering & export](rendering.md) | Backends (OpenGL, SVG, Skia), PNG/PDF, antialiasing, transparency, intersections, markers, text, performance |
| [Custom plottables](custom-plottables.md) | Build your own plottable, step by step (`Quiver3D`, `Bubble3D`) |
| [CFD and geometry](cfd.md) | Preserved scale, no axes, scalar fields, transparency, export |
| [Architecture](architecture.md) | How Plot3D maps to ScottPlot 5, the render pipeline, `RenderPack`, camera, coordinates, geometry caching |

## Minimal example

```csharp
var controlPlot = new ControlPlot3D { Dock = DockStyle.Fill };   // WinForms control (OpenGL)
Controls.Add(controlPlot);

Plot plot = controlPlot.Plot;
var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3);
plot.Add.Colorbar(surface, "z");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x", "y", "z");
plot.Title("sin(x)·cos(y)");

plot.SaveSvg("plot.svg", 1000, 750);     // no dependencies
plot.SavePng("plot.png", 1000, 750);     // Plot3D.Skia
```

## How these docs are built

The cookbook figures are not hand-made screenshots. Each recipe is a C# method in
[`src/tests/Plot3D.Examples/Cookbook`](../src/tests/Plot3D.Examples/Cookbook). The render tests
(`src/tests/Plot3D.RenderTests`) run them all on every commit, and `tools/make_docs.py` copies each method's code onto
its page next to the figure. The demos (web, WinForms, Avalonia) list the same recipes.
