[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · **Blazor** · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Blazor WebAssembly

`Plot3D.Blazor` puts interactive 3D plots in the browser. The `<Plot3DView>` component shows a `Plot`, with the same
API as the desktop controls, running in .NET inside the page. Mouse and touch both work: one finger rotates, and two
fingers zoom and pan around the point between them. Skia paints the plot on WebGL, or on the CPU.

**[Open the live demo](https://juliosfernandes.github.io/Plot3D/)**: the whole cookbook, with a property inspector
and an editor for typed functions.

```razor
@using Plot3D
@using Plot3D.Blazor

<Plot3DView Plot="@plot" Style="width:100%;height:600px" />

@code {
    Plot plot = new Plot();

    protected override void OnInitialized()
    {
        plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3, 60, 60);
        plot.Axes.ApplyStyle(AxesStyle.Matlab);
    }
}
```

<img src="images/blazor/blazor-demo.png" width="640" alt="Blazor demo">

## `<Plot3DView>` parameters

| Parameter | Default | Effect |
|---|---|---|
| `Plot` | — | the plot to show; assigning another one disposes the previous plot |
| `Style` | `width:100%;height:500px` | CSS of the container |
| `UseGpu` | `true` | paint with Skia on WebGL; `false` uses Skia's CPU rasterizer |
| `FastWhileDragging` | `true` | while dragging, skip intersection splitting and antialiasing; full quality when you let go |
| `SmoothShadingWhileDragging` | `true` | keep smooth shading while dragging (costs about the same as flat colors) |
| `OnFrame` | — | receives each frame's time in ms (`LastRenderMilliseconds` and `LastPaintMilliseconds` split it into scene and paint) |

After changing a plottable from code, call `Invalidate()` on it if its data changed, then `view.Refresh()` (keep a
reference with `@ref`).

## Property inspector

`<PlotInspector>` shows every element of a plot in a tree (plottables, axes, camera, lighting, legend) and edits any
property with a matching input: checkboxes, numbers, text, colors, and drop-downs for enums and replaceable parts
such as colormaps. It works with any plottable, including your own, because it reads properties by reflection.

```razor
<Plot3DView @ref="view" Plot="@plot" />
<PlotInspector Plot="@plot" OnChanged="_ => view.Refresh()" />

@code {
    Plot plot = new Plot();
    Plot3DView view;
}
```

`OnChanged` receives the edited object, in case you need to react (for example, autoscale after changing a
function).

## Building and publishing

- Install the WebAssembly tools once: `dotnet workload install wasm-tools` (with an SDK newer than .NET 8, install
  `wasm-tools-net8`).
- `dotnet publish -c Release` produces a static site in `wwwroot`: host it anywhere static files are served (GitHub
  Pages, Netlify, Cloudflare Pages, a CDN). If it is not served from the domain root, set `<base href>` in
  `index.html` accordingly.
- The demo is compiled ahead of time (`RunAOTCompilation`), which makes interaction roughly 1.5× faster at the cost
  of a larger download.
