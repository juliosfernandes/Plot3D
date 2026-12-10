[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · **Avalonia** · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Avalonia (Windows, Linux, macOS)

`Plot3D.Avalonia` provides `AvaPlot3D`, the Avalonia counterpart of `ControlPlot3D`. It has the same interactions (right
button rotates, middle button pans 1:1, wheel zooms at the cursor) and the same API (`Plot`, `Reset`, `Refresh`). It
is an SDK-style project (Avalonia 11, netstandard2.0).

```csharp
using Plot3D;
using Plot3D.Avalonia;

var view = new AvaPlot3D();
view.Plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3, 60, 60);
view.Plot.Axes.ApplyStyle(AxesStyle.Matlab);
window.Content = view;
```

<img src="images/avalonia/avaplot-headless.png" width="560" alt="AvaPlot3D frame">

*A frame captured in CI by the headless test (Linux, no screen).*

## How it draws

| `Rendering` | What happens |
|---|---|
| `Auto` (default) | OpenGL if the platform offers it; Skia if there is no OpenGL or something fails |
| `OpenGL` | OpenGL only |
| `Skia` | Skia only (software painter); also the mode used by headless tests |

- **OpenGL**: `GlPlotView` (on Avalonia's `OpenGlControlBase`) draws with `OpenGlBackend` into its own framebuffer,
  with depth and **4× MSAA** (`GlFramebuffer`), then copies the result to Avalonia's framebuffer. On Windows,
  Avalonia usually provides OpenGL ES 3.0 (ANGLE), and the `Es30` profile is picked automatically from the context
  version. On Linux and macOS it uses desktop OpenGL.
- **Skia**: `SkiaPlotView` builds the primitives on the UI thread and paints them on Avalonia's render thread, with a
  backend per frame.
- `ActiveRenderer` tells you what is drawing (for example `OpenGL ES: OpenGL ES 3.0.0 (ANGLE ...)` or `Skia`), and
  `LastFallbackReason` tells you why it fell back to Skia, if it did.

Pixels are physical (logical size × screen scaling), as in WinForms.

## Demo and tests

- `src/tests/Plot3D.Avalonia.Demo`: the cookbook in a window, with the active renderer in the status bar
  (`dotnet run --project src/tests/Plot3D.Avalonia.Demo`).
- `src/tests/Plot3D.AvaloniaTests`: Avalonia headless in CI. It renders a frame, checks its content, and simulates a
  mouse drag that must rotate the camera.
- The control's OpenGL path (MSAA framebuffer + copy) is tested in CI with OSMesa, in both profiles.
