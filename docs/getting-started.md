[Home](README.md) · **Getting started** · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Getting started

## Requirements

Plot3D builds two ways from the same source files:

| | .NET Framework (Visual Studio 2017+) | SDK-style (`dotnet` CLI, any OS) |
|---|---|---|
| Projects | `X.csproj` (classic format, `packages.config`) | `X.Standard.csproj`, Avalonia, Blazor, tests |
| Targets | .NET Framework 4.6.1, C# 7.3 | .NET Standard 2.0 (libraries), .NET 8 (apps, Blazor) |
| Solution | `src/Plot3D.sln` (opens in VS2017 Express) | `dotnet build <project>` |

| Package | Dependencies |
|---|---|
| `Plot3D` (core) | none (`System.Numerics.Vectors` on .NET Framework) |
| `Plot3D.OpenGL` | none: its own OpenGL bindings; needs an OpenGL 3.3 core or OpenGL ES 3.0 context from the host |
| `Plot3D.WinForms` | OpenTK 3.3.3 and OpenTK.GLControl 3.3.3, used privately to create the GL context: your project does not reference them, their DLLs just have to be next to the executable (a project reference to `Plot3D.WinForms` copies them) |
| `Plot3D.Skia` | SkiaSharp 2.88.9 (+ `SkiaSharp.NativeAssets.Linux` on Linux) |
| `Plot3D.Avalonia` | Avalonia 11.2 |
| `Plot3D.Blazor` | SkiaSharp.Views.Blazor 2.88.9 |

There are no NuGet packages yet. Clone the repository and add references to the projects you need (or build them and
reference the DLLs).

On .NET Framework, SkiaSharp uses its `lib\netstandard2.0` assembly. In your executable, keep
`<AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>` so the versions of `System.Memory` and friends
resolve.

## Which projects to reference

| You want to | Reference |
|---|---|
| Export SVG from a console app, service or test | `Plot3D` |
| Export PNG, JPEG or PDF | `Plot3D` + `Plot3D.Skia` |
| Show an interactive plot in WinForms | `Plot3D` + `Plot3D.OpenGL` + `Plot3D.WinForms` |
| Show an interactive plot in Avalonia | `Plot3D` + `Plot3D.OpenGL` + `Plot3D.Skia` + `Plot3D.Avalonia` |
| Show an interactive plot in the browser | `Plot3D` + `Plot3D.Skia` + `Plot3D.Blazor` |

The core does not depend on any UI framework, OpenGL or Skia. Math uses `System.Numerics` (`Vector3`, `Vector4`,
`Matrix4x4`) and `Plot3D.Vector3d` / `Coordinates3D` (double precision).

## Your first plot (WinForms)

```csharp
using Plot3D;
using Plot3D.WinForms;

public class MainForm : Form
{
    private readonly ControlPlot3D controlPlot = new ControlPlot3D { Dock = DockStyle.Fill };

    public MainForm()
    {
        Controls.Add(controlPlot);
        Plot plot = controlPlot.Plot;

        var surface = plot.Add.Function((x, y) => Math.Exp(-(x * x + y * y)), -2, 2, -2, 2, 50, 50);
        surface.ShowEdges = true;
        plot.Axes.SetLabels("x", "y", "z");
    }
}
```

- `new ControlPlot3D(8)` sets the number of MSAA samples (default 8).
- `controlPlot.Reset(newPlot)` replaces the whole plot (the old one releases its GPU resources).
- After changing a plottable's data, call `Invalidate()` on it and then `controlPlot.Refresh()`.
- The control survives having its handle recreated (moved to another parent, a splitter layout rebuilt): it starts a new
  OpenGL backend for the new context and uploads everything again. A frame that fails does not disable the control;
  its exception is in `controlPlot.LastRenderError`.
- It can share a form with other OpenGL controls (OpenTK, SharpGL...): after drawing, it makes the thread's previous
  OpenGL context current again, so a control that does not call `MakeCurrent` before each frame keeps drawing in its own
  context. `VSync` is off by default, because with several OpenGL windows on the UI thread each synchronized swap blocks
  it.

<img src="images/cookbook/quickstart-surface-from-function.png" width="480" alt="Surface from a function">

For other hosts, see [Avalonia](avalonia.md), [Blazor](blazor.md) and [Headless](headless.md).

## Adding data

Everything starts at `plot.Add`, as in ScottPlot:

```csharp
plot.Add.Function(f, xMin, xMax, yMin, yMax, nx, ny);              // Surface3D of z = f(x, y)
plot.Add.Expression("sinc(sqrt(x^2 + y^2))", -15, 15, -15, 15);   // the same, typed as text
plot.Add.Surface(xs, ys, zs);                                     // Surface3D from a grid (X, Y vectors + Z matrix)
plot.Add.ParametricSurface((u, v) => ..., u0, u1, v0, v1, nu, nv); // surfaces that fold or close
plot.Add.Sphere(center, radius);
plot.Add.TriSurface(xs, ys, zs);                                  // scattered points → Delaunay
plot.Add.Auto(xs, ys, zs);                                        // grid, Delaunay or line: decided from the points
plot.Add.Scatter(xs, ys, zs);                                     // line + markers
plot.Add.ScatterLine(xs, ys, zs) / ScatterPoints(...)
plot.Add.Colorbar(source, "title");
plot.Add.Annotation("text", Alignment.UpperLeft);                 // text in pixels
plot.Add.Text("label", x, y, z);                                  // text pinned to a 3D point
plot.Add.PlaneText("text", origin, right, up, height);            // text lying on a plane
plot.Add.Plottable(myPlottable);                                  // any IPlottable3D
```

See the [plottable catalog](plottables.md), [colormaps and palettes](colors.md) and the [cookbook](cookbook/README.md).

## Saving files

```csharp
plot.SaveSvg("plot.svg", 1200, 900);    // Plot3D (no dependencies)
plot.SavePng("plot.png", 1200, 900);    // Plot3D.Skia (2× supersampling by default)
plot.SaveJpeg("plot.jpg", 1200, 900);
plot.SavePdf("plot.pdf", 1200, 900);    // vector
string svg = plot.GetSvgXml(800, 600);
```

Exporting does not touch the camera or the on-screen state, and none of it needs a window. See
[Headless](headless.md) (console, batch, web services, tests) and [Rendering & export](rendering.md).

## Mouse and keyboard (defaults)

| Input | Action |
|---|---|
| Right drag | rotate |
| Middle drag | 1:1 pan (the point you grab stays under the cursor) |
| Wheel | zoom, keeping the point under the cursor fixed |
| Left button | nothing: it is yours (selection, dragging data...) |
| **A** · **F** · **R** · **0–3** · **P** | autoscale · autozoom · reset · views (iso, XY, XZ, YZ) · orthographic/perspective |
| One finger / two fingers (touch, Blazor) | rotate / zoom and pan between the fingers |

These are only defaults: you can remap any of them, add selection, or write your own responses. See
[Interaction](interaction.md#changing-the-interactions) and the [Mouse and keyboard recipes](cookbook/interaction.md).

## Running the demos and tests

- **WinForms**: open `src/Plot3D.sln`, set `Plot3D.Demo` as the startup project and run it. The tree on the left lists
  every recipe, the inspector on the right edits any property, and **Export** saves SVG, PNG or PDF of what is on
  screen.
- **Avalonia**: `dotnet run --project src/tests/Plot3D.Avalonia.Demo`.
- **Blazor**: `dotnet run --project src/tests/Plot3D.Blazor.Demo` (needs `dotnet workload install wasm-tools`), or open
  the [live demo](https://juliosfernandes.github.io/Plot3D/).
- **Render tests**: `src\tests\Plot3D.RenderTests\bin\Release\Plot3D.RenderTests.exe render-output` renders every figure
  and runs the numerical checks (hit testing, exact pan/zoom, occlusion...). Then
  `python tools/make_docs.py render-output` updates the cookbook pages.
- If you add `.cs` files, `python tools/gen_csproj.py` regenerates the VS2017 `.csproj` files.
