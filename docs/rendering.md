[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · **Rendering & export** · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Rendering and export

A plot can be drawn by three backends, and the same code works with all of them:

| Backend | Package | Used for |
|---|---|---|
| OpenGL | `Plot3D.OpenGL` | interactive controls on the desktop (WinForms, Avalonia) |
| SVG | `Plot3D` | vector files, with no dependencies |
| Skia | `Plot3D.Skia` | PNG, JPEG and PDF files; interactive drawing in the browser, and in Avalonia without OpenGL |

## Exporting

```csharp
plot.SaveSvg("plot.svg", 1200, 900);    // vector, no dependencies
plot.SavePng("plot.png", 1200, 900);    // Plot3D.Skia, 2× supersampling (GetImage(w, h, supersampling))
plot.SaveJpeg("plot.jpg", 1200, 900, quality: 90);
plot.SavePdf("plot.pdf", 1200, 900);    // vector
string svg = plot.GetSvgXml(800, 600);  // in memory; also GetPngBytes, GetPdfBytes
```

Exporting does not change the camera or what is on screen, so you can export from an interactive control at any time.
The size is the size of the figure; fonts, line widths and markers are in pixels of that size.

| Format | Strengths | Caveats |
|---|---|---|
| SVG | vector, no dependencies, opens in browsers and Inkscape | files grow with the triangle count |
| PNG / JPEG | fast, predictable size, best for large meshes | raster |
| PDF | vector, for papers and reports | like SVG, size grows with the mesh; some Linux viewers (poppler) wash out translucent gradients |

## What to expect from vector output

SVG and PDF have no depth buffer, so Plot3D sorts the scene itself. These are the cases that usually go wrong in
vector 3D output, and what Plot3D does about them:

- **Smooth colors.** Each triangle's colors vary across it (colormap and lighting), and SVG/PDF reproduce that with
  gradients, so surfaces look smooth rather than faceted.
- **Intersecting surfaces.** Where two surfaces cross, triangles are split along the intersection and ordered by
  their real in-front/behind relation, so the cut is clean instead of jagged. Only scenes with more than one surface
  pay for this; for two 200×200 meshes it costs a few hundred milliseconds per export. Turn it off with
  `new SvgBackend { ResolveIntersections = false }` and `plot.Render(backend, w, h)` if you need speed over accuracy.
- **Transparency.** A surface is transparent when its `Opacity` is below 1 or any of its colors has alpha below 255.
  Transparent surfaces are drawn after opaque ones and sorted back to front, so they look the same from every side and
  overlaps darken consistently, as in MATLAB.
- **Seams.** Neighboring opaque triangles are drawn so that no hairline gaps show between them.

<table><tr>
<td><img src="images/cookbook/cfd-transparent-layers.png" width="380" alt="transparent layers"></td>
<td><img src="images/tests/smooth-vertex-colors.png" width="380" alt="smooth vertex colors"></td>
</tr></table>

A surface that cuts through *itself* is not split, so its depth order can still be wrong where it does.

## Antialiasing

| | OpenGL | SVG / Skia |
|---|---|---|
| Faces and lines | MSAA (`new ControlPlot3D(samples)`, default 8; 4× in Avalonia) | the 2D engine's antialiasing |
| Translucent faces | MSAA | PNGs render at 2× and are downscaled |
| Markers and text | smoothed in the shader | vector shapes and native text |

## Markers

As in ScottPlot, marker size and outline width are **in screen pixels**: they do not change with zoom or rotation.
Shapes: `FilledCircle`, `OpenCircle`, `FilledSquare`, `OpenSquare`, `FilledDiamond`, `OpenDiamond`,
`FilledTriangleUp`, `OpenTriangleUp`, `Cross`, `Eks`. Surfaces can also show markers on their nodes.

<img src="images/cookbook/scatter-marker-shapes.png" width="480" alt="marker shapes">

## Text

There are three kinds (see [Plottables](plottables.md#text)): in pixels (`Annotation`), pinned to points (`Text3D`),
and lying on 3D planes (`PlaneText3D`, which rotates with the scene and can be hidden by surfaces).

Text looks the same in every backend: all of them lay it out with Liberation Sans metrics (the same widths as Arial).
OpenGL uses an embedded font atlas, so it needs no installed font. Skia uses the font you ask for when it is
installed and falls back to the embedded Liberation Sans otherwise (containers, the browser).

<img src="images/tests/text-kinds.png" width="480" alt="text kinds">

## Performance tips

- Geometry is rebuilt only when data changes. After changing a plottable's data, call `Invalidate()` on it; rotating,
  panning and zooming cost almost nothing.
- For many or large figures, prefer PNG: SVG and PDF grow with the number of triangles.
- In the browser, keep `FastWhileDragging` on (the default): the plot is simplified while you drag and drawn at full
  quality when you let go.

## Known limitations

- Vertices go to the GPU as `float` in data coordinates, so data with a large offset (1e6 ± 1) loses precision.
  Subtract the offset before plotting.
- There is no native WPF control yet; use `ControlPlot3D` in a `WindowsFormsHost`.
