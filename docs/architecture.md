[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · [Colors](colors.md) · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · **Architecture**

# Architecture

This page is for contributors and for anyone writing advanced customizations (render actions, backends, controls
for new platforms). Plot3D's design follows ScottPlot 5, so most concepts carry over directly.

## ScottPlot 5 → Plot3D

| ScottPlot 5 | Plot3D |
|---|---|
| `Plot` (`Add`, `Axes`, `Legend`, `RenderManager`, `PlottableList`) | `Plot` (same members + `Camera`, `Lighting`, `Title()`) |
| `IPlottable { IsVisible, Axes, LegendItems, GetAxisLimits(), Render(rp) }` | `IPlottable3D` (the same, with `AxisLimits3D`) |
| `IAxes { XAxis, YAxis, DataRect, GetPixel() }` / `Axes` | `IAxes3D { XAxis, YAxis, ZAxis, Scene, DataToClip, TryGetPixel() }` / `Axes3D` |
| `IAxis : IPanel` (`Range`, `Label`, `TickGenerator`, `FrameLineStyle`) | `IAxis3D : IPanel3D` / `XAxis3D`, `YAxis3D`, `ZAxis3D` (+ `TickDirection`, `TickLength`, minor ticks) |
| `IGrid` / `DefaultGrid` | `IGrid3D` / `DefaultGrid3D` (panes, major/minor grid, box) |
| `AxisManager` (`AutoScale`, `SetLimits`, `Rules`, `AutoScaler`) | `AxisManager3D` (+ `ApplyStyle`, `FillMode`, `EqualScale`, `Frameless`) |
| `IAutoScaler` / `FractionalAutoScaler` | `IAutoScaler` / `FractionalAutoScaler3D` |
| `IAxisRule`, `IManagesAxisLimits`, `IRenderLast` | the same |
| `ITickGenerator` / `NumericAutomatic` | the same (with minor ticks) |
| `IHasLine`, `IHasMarker`, `IHasLegendText`, `IHasColormap` | the same + `IHasColorAxis` (colorbar source) |
| `LineStyle`, `MarkerStyle`, `LegendItem`, `Legend` | the same (+ `LinePattern`) |
| `IRenderAction`, `RenderPack`, `RenderManager` | the same |
| `IPlotControl` | `IPlotControl3D` (`ControlPlot3D`, `AvaPlot3D`) |
| `UserInputProcessor`, `IUserAction`, `IUserActionResponse`, `ResponseInfo` | the same |
| `IGetNearest` | `IHitTestable` (+ `ISelectable`, `IOccluder`) |
| `DataRect` (frame pixels) | `SceneTransform` (camera + frame viewport) |

3D-specific additions: `Camera` and `CameraState` (`rp.Camera`), `SceneTransform` (`rp.Scene`), `AxesLayout`
(`rp.AxesLayout`), `Lighting`, `ITransparent`, `IOccluder`, `IGpuResource`, `IPreparable`, `IReservesPlotArea`, and
the orientation gizmo.

## Packages

```
Plot3D            net461 + netstandard2.0   core + SVG, no platform dependencies
Plot3D.Skia       net461 + netstandard2.0   PNG/JPEG/PDF and software drawing for interactive hosts
Plot3D.OpenGL     net461 + netstandard2.0   window-independent GPU backend (GL 3.3 core / GLES 3 / WebGL2), own bindings
Plot3D.WinForms   net461                    ControlPlot3D: a UserControl with a private OpenTK GLControl for the context
Plot3D.Avalonia   netstandard2.0            AvaPlot3D: OpenGlControlBase (GPU) or Skia drawing
Plot3D.Blazor     net8.0                    <Plot3DView>: Skia on WebGL or the CPU; <PlotInspector>
```

The core only knows `IRenderBackend`. Each control creates a context (GL or Skia), picks the backend and forwards
mouse or touch input to the `UserInputProcessor`, so a new platform is a thin control of a few hundred lines.

Every library builds from one set of source files through two project files: a classic `X.csproj` (.NET Framework
4.6.1, C# 7.3, opens in Visual Studio 2017) and an SDK-style `X.Standard.csproj` (netstandard2.0).

## Backends

No plottable calls a graphics API. Everything goes through `rp.Graphics` (`IRenderBackend`), the counterpart of
ScottPlot's `SKCanvas`:

```
IRenderBackend   BeginFrame · Clear · SetViewport · Draw(MeshData, PrimitiveKind, toClip, DrawStyle) · DrawText · DrawTextInFrame · MeasureText
 ├─ OpenGlBackend              each MeshData becomes a VAO/VBO, re-uploaded only when its Version changes
 └─ SoftwareBackendBase        CPU projection + lighting + painter's algorithm → 2D primitives
     ├─ SvgBackend             LINQ to XML
     └─ SkiaBackend            raster, PDF, and interactive drawing
```

- `MeshData`: positions, colors, normals and indices in data units, with a `Version`.
- `DrawStyle`: uniform or per-vertex color, lighting, `Opacity`, `DepthMode`, `PushBack` (lines on top of faces),
  marker shape and size.
- The software painter splits intersecting triangles (a BVH per mesh and Möller's triangle test, cached until the
  mesh changes) and orders overlapping primitives by a plane test and a topological sort (Newell's method), falling
  back to depth order elsewhere.
- OpenGL draws lines and markers as screen-space quads built in the vertex shader (any width, also on GLES/WebGL2),
  and text from an embedded signed-distance-field atlas (`tools/gen_font_atlas.py`).

## Render pipeline

`RenderManager.RenderActions` is an editable list: you can remove, replace or insert actions, as in ScottPlot.

```mermaid
flowchart TD
    A[ClearCanvas] --> B[ReplaceNullAxesWithDefaults]
    B --> C[AutoScaleUnsetAxes]
    C --> D[ExecutePlottableAxisManagers]
    D --> E[ApplyAxisRules]
    E --> F["CalculateScene<br/>rp.Camera, rp.Scene, rp.PlotArea, rp.AxesLayout"]
    F --> G["PrepareGpuResources<br/>IPreparable: geometry only when data changes"]
    G --> H[RegenerateTicks]
    H --> I[RenderGridsBelowPlottables]
    I --> J["RenderPlottables<br/>opaque, then transparent"]
    J --> K[RenderGridsAbovePlottables]
    K --> L["RenderPanels<br/>axes: line, ticks, labels"]
    L --> M[RenderLegends]
    M --> N["RenderPlottablesLast<br/>IRenderLast: colorbar, annotations"]
    N --> O[RenderOrientationGizmo]
    O --> P["RenderOverlays<br/>plot.Overlays: title, player bar, HUD"]
```

## RenderPack

The `RenderPack` is what every action and every plottable receives each frame:

| Member | What it is |
|---|---|
| `Plot` | the plot (to read `CurrentHover`, `Axes`, and so on) |
| `Size` | target size in pixels |
| `Graphics` | the `IRenderBackend` (OpenGL, SVG, Skia...), the counterpart of ScottPlot's `SKCanvas` |
| `Primitives` | helpers to draw lines and points in batches |
| `Camera` | the frame's `CameraState`: position, target, `Forward/Right/Up`, azimuth, elevation, projection |
| `Scene` | `SceneTransform`: view, projection (with stretch), viewport, light and view directions |
| `PlotArea` | the pixel rectangle the axes box is fitted into (without the margins) |
| `AxesLayout` | which box faces are at the back (grid, panes) and which edges carry the axes |
| `DrawText` | a shortcut for 2D text |

### The camera in the RenderPack

Axes, grid and any plottable can decide what to draw based on where the camera is. `AxesLayout` picks the back faces
(so the grid never covers the data) and the front edges that carry ticks and labels, as in mplot3d and MATLAB.
Plottables can use the same information: `rp.Camera.IsFacing(...)`, `DirectionToViewer(...)`, `IsCameraAbove`. As
you rotate, labels move to another edge automatically:

<img src="images/tests/octants.png" width="720" alt="axes labels in the eight octants">

## Coordinates

```
data ──DataToWorld──▶ box [-BoxAspect, +BoxAspect] ──View──▶ camera ──Projection (+ stretch)──▶ clip ──▶ pixel
```

- Matrices and vectors come from `System.Numerics` (`Matrix4x4`, `Vector3`, `Vector4`), in row-vector convention
  (`v' = v * M`). Projections follow OpenGL clip space (z in [−w, w]).
- `Axes3D.DataToWorld` is diagonal (a translation and a scale per axis). With `EqualScale`, the scale is the same on
  all three axes.
- Normals go to world space multiplied by `Axes.NormalScale` (the inverse scale).
- With `FillMode = StretchToFill` (the default), a 2D matrix after the projection stretches the projected box to fill
  the plot area, as in MATLAB, capped by `MaxStretch`. That is why everything that projects (rendering, labels, hit
  testing, pan/zoom) uses the same `SceneTransform`.
- The camera is orthographic by default (`Camera.Orthographic`).

## Cached geometry

1. Plottables implement `IPreparable`. In `Plottable3DBase`, `BuildGeometry()` builds a `MeshData` **in data units**
   and only runs after you call `Invalidate()` (the data changed).
2. `OpenGlBackend` compiles each `MeshData` into a VAO/VBO and re-uploads it only when `MeshData.Version` changes.
3. Pan, rotation and zoom only change the `uMvp` matrix: no per-vertex work on the CPU.
4. The grid lives in `CachedGeometry` keyed by a `GeometryKey` (limits, ticks, camera octant).
5. Text is cached; each frame only projects positions.
6. Rendering is on demand: the control redraws only when an interaction asks for it.

The software backends (SVG, Skia) use the same `MeshData`, projected on the CPU at draw time.
