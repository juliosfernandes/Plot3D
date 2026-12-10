[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · **Headless** · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Headless figures

The `Plot3D` core does not depend on Windows Forms, OpenGL or a window. You can build and export a `Plot` in a
**console app**, a **web service**, a **batch job** or an **automated test**. That is how this repository's CI
produces every figure in the docs: a console executable on a machine with no screen.

| Output | Package | API |
|---|---|---|
| SVG (file or text) | `Plot3D` only | `plot.SaveSvg(path, w, h)`, `plot.GetSvgXml(w, h)` |
| PNG / JPEG | `Plot3D.Skia` | `plot.SavePng`, `plot.SaveJpeg`, `plot.GetPngBytes`, `plot.GetImageBytes` |
| PDF (vector) | `Plot3D.Skia` | `plot.SavePdf`, `plot.GetPdfBytes` |
| Any format | your `IRenderBackend` | `plot.Render(backend, w, h)` |

You do not need `Plot3D.WinForms` or OpenTK. OpenGL only comes into play when the plot is shown in an interactive
control.

The examples below live in
[`src/tests/Plot3D.RenderTests/HeadlessExamples.cs`](../src/tests/Plot3D.RenderTests/HeadlessExamples.cs). They run on
every commit in CI, which checks the files they produce.

## Console app: one figure, three formats

```csharp
using Plot3D;
using Plot3D.Skia;   // only for PNG/PDF

class Program
{
    static void Main()
    {
        var plot = new Plot();
        var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
        surface.ShowEdges = true;
        plot.Add.Colorbar(surface, "z");
        plot.Axes.ApplyStyle(AxesStyle.Matlab);
        plot.Axes.SetLabels("x", "y", "z");
        plot.Title("peaks(49)");

        plot.SaveSvg("peaks.svg", 1000, 750);   // Plot3D only
        plot.SavePng("peaks.png", 1000, 750);   // Plot3D.Skia
        plot.SavePdf("peaks.pdf", 1000, 750);   // Plot3D.Skia
    }
}
```

(`SampleData.Peaks` is MATLAB's `peaks` function, from `Plot3D.Examples`.)

<img src="images/headless/peaks.png" width="560" alt="peaks surface">

The size you pass is the size of the figure, independent of any window. Fonts, markers and line widths are in pixels
of that size.

## Animation frames (turntable)

Changing the camera and saving again does not rebuild the geometry: only the projection changes. Here is the
MATLAB-style peaks surface in 72 frames, one every 5°:

```csharp
var plot = new Plot();
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
surface.ShowEdges = true;
plot.Add.Colorbar(surface, "z");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x", "y", "z");
plot.Axes.FillMode = AxesFillMode.Cube;   // the same framing in every frame
plot.Camera.Elevation = 30;
plot.AutoZoom();

for (int frame = 0; frame < 72; frame++)
{
    plot.Camera.Azimuth = -60 + 5 * frame;
    plot.SavePng(string.Format("turntable_{0:00}.png", frame), 800, 600);
}
```

<img src="images/headless/peaks.gif" width="480" alt="turntable animation">

`ffmpeg -framerate 24 -i turntable_%02d.png -pix_fmt yuv420p turntable.mp4` turns the frames into a video. Without
`FillMode = Cube`, the box is stretched to fill the window and changes size from one frame to the next.

## Parameter sweep (batch)

One figure per case, with the same Z limits so they can be compared:

```csharp
foreach (double k in new[] { 0.5, 1.0, 2.0 })
{
    var plot = new Plot();
    plot.Add.Function((x, y) => Math.Sin(k * x) * Math.Cos(k * y), -3, 3, -3, 3, 60, 60);
    plot.Axes.SetLimitsZ(-1, 1);
    plot.Title(string.Format("sin({0}x)·cos({0}y)", k));
    plot.SavePng(string.Format("sweep_k{0:0.0}.png", k), 480, 360);
}
```

<img src="images/headless/sweep.png" width="760" alt="parameter sweep">

## In memory: web services

`GetSvgXml` returns the SVG as text, and `GetPngBytes` / `GetPdfBytes` return the encoded file. Nothing is written
to disk.

```csharp
var plot = new Plot();
plot.Add.Sphere(new Coordinates3D(0, 0, 0), 1, 36, 24);
plot.Axes.EqualScale = true;

string svg = plot.GetSvgXml(600, 450);       // "image/svg+xml"
byte[] png = plot.GetPngBytes(600, 450);     // "image/png"
```

In an ASP.NET MVC 5 controller (.NET Framework):

```csharp
public ActionResult Surface(double k = 1)
{
    var plot = new Plot();
    plot.Add.Function((x, y) => Math.Sin(k * x) * Math.Cos(k * y), -3, 3, -3, 3, 60, 60);
    return File(plot.GetPngBytes(800, 600), "image/png");
}
```

## Linux and .NET 8: a ready-made web server (`src/tests/Plot3D.WebDemo`)

The libraries also build for netstandard2.0 (`*.Standard.csproj`, from the same source files as the VS2017
projects), so they run on .NET 8 on Linux, in a container. `Plot3D.WebDemo` is an ASP.NET Core minimal API that
renders any cookbook recipe on demand:

| Route | Response |
|---|---|
| `/` | HTML gallery (one SVG per recipe) |
| `/plot/{recipe}.svg`, `.png`, `.pdf` | the figure; optional `w`, `h`, `az`, `el` query parameters |
| `/recipes` | the recipe list as JSON |

```csharp
app.MapGet("/peaks.png", (double k) =>
{
    var plot = new Plot();
    plot.Add.Function((x, y) => Math.Sin(k * x) * Math.Cos(k * y), -3, 3, -3, 3, 60, 60);
    return Results.File(plot.GetPngBytes(800, 600), "image/png");   // also GetSvgXml, GetPdfBytes
});
```

With Docker, from the repository root:

```bash
docker build -f src/tests/Plot3D.WebDemo/Dockerfile -t plot3d-web .
docker run -p 8080:8080 plot3d-web          # http://localhost:8080
```

The server listens on the port in the `PORT` environment variable, as Render and Cloud Run expect. On Linux,
SkiaSharp needs the `SkiaSharp.NativeAssets.Linux` package. If no usable font is installed, Plot3D.Skia falls back to
its embedded Liberation Sans, so text always renders. The `linux-net8` CI job builds the image, starts the container
and requests SVG, PNG and PDF on every push.

## Automated tests

Without a window, a test can render and inspect the result: the pixel position of a data point
(`plot.TryGetPixel`), hit testing (`plot.HitTest`), pan and zoom (`plot.PanBy`, `plot.ZoomAt`) and the SVG itself.
This repository's tests do exactly that (exact pan, occlusion in hit testing, custom plottables). To make pixel
queries without saving a file, render once to update `plot.LastRender`:

```csharp
plot.RenderScreen(new SvgBackend(), 800, 600);   // using Plot3D.Rendering.Svg;
Pixel p;
plot.TryGetPixel(new Coordinates3D(0, 1.58, 8.1), out p);
HitTestResult hit = plot.HitTest(p, 6);
```

## Notes

- Exporting does not change the camera or `plot.LastRender`. `plot.RenderScreen(...)` does: it is a real on-screen
  render.
- PNGs use 2× supersampling by default (`plot.GetImage(w, h, supersampling)`).
- SkiaSharp needs its native library (`SkiaSharp.NativeAssets.Win32` on Windows, `SkiaSharp.NativeAssets.Linux` on
  Linux). SVG needs nothing beyond .NET.
- For many large figures, PNG is lighter than SVG/PDF: vector files grow with the number of triangles.
