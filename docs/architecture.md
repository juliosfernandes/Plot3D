[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · **Arquitetura** · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Arquitetura

A biblioteca segue as abstrações do ScottPlot 5. Quem conhece o ScottPlot reconhece `Plot`, `plot.Add`,
`IPlottable`, `IAxes`, `AxisManager`, `RenderManager` com suas render actions, `RenderPack`,
`UserInputProcessor` e o fato de que **eixos não são plottables**: os plottables são desenhados *dentro* dos
eixos, e os eixos são desenhados por render actions próprias.

## ScottPlot 5 → Plot3D

| ScottPlot 5 | Plot3D |
|---|---|
| `Plot` (`Add`, `Axes`, `Legend`, `RenderManager`, `PlottableList`) | `Plot` (mesmos membros + `Camera`, `Title()`) |
| `IPlottable { IsVisible, Axes, LegendItems, GetAxisLimits(), Render(rp) }` | `IPlottable3D` (idem, com `AxisLimits3D`) |
| `IAxes { XAxis, YAxis, DataRect, GetPixel() }` / `Axes` | `IAxes3D { XAxis, YAxis, ZAxis, Scene, DataToClip, TryGetPixel() }` / `Axes3D` |
| `IAxis : IPanel` (`Range`, `Label`, `TickGenerator`, `FrameLineStyle`) | `IAxis3D : IPanel3D` / `XAxis3D`, `YAxis3D`, `ZAxis3D` (+ `TickDirection`, `TickLength`, ticks menores) |
| `IGrid` / `DefaultGrid` | `IGrid3D` / `DefaultGrid3D` (painéis, grade maior/menor, box) |
| `AxisManager` (`AutoScale`, `SetLimits`, `Rules`, `AutoScaler`) | `AxisManager3D` (+ `ApplyStyle`, `FillMode`, `EqualScale`, `Frameless`) |
| `IAutoScaler` / `FractionalAutoScaler` | `IAutoScaler` / `FractionalAutoScaler3D` |
| `IAxisRule`, `IManagesAxisLimits`, `IRenderLast` | idem |
| `ITickGenerator` / `NumericAutomatic` | idem (com ticks menores) |
| `IHasLine`, `IHasMarker`, `IHasLegendText`, `IHasColormap` | idem + `IHasColorAxis` (fonte de colorbar) |
| `LineStyle`, `MarkerStyle`, `LegendItem`, `Legend` | idem (+ `LinePattern`) |
| `IRenderAction`, `RenderPack`, `RenderManager` | idem |
| `IPlotControl` | `IPlotControl3D` (`FormsPlot3D`) |
| `UserInputProcessor`, `IUserAction`, `IUserActionResponse`, `ResponseInfo` | idem |
| `IGetNearest` | `IHitTestable` (+ `ISelectable`, `IOccluder`) |
| `DataRect` (pixels do frame) | `SceneTransform` (câmera + viewport do frame) |

Adições próprias do 3D: `Camera` e `CameraState` (`rp.Camera`), `SceneTransform` (`rp.Scene`), `AxesLayout`
(`rp.AxesLayout`), `ITransparent`, `IOccluder`, `IGpuResource`, `IPreparable`, `IReservesPlotArea` e o gizmo
de orientação.

## Pipeline de renderização

`RenderManager.RenderActions` é uma lista editável (dá para remover, trocar ou inserir actions, como no ScottPlot):

```mermaid
flowchart TD
    A[ClearCanvas] --> B[ReplaceNullAxesWithDefaults]
    B --> C[AutoScaleUnsetAxes]
    C --> D[ExecutePlottableAxisManagers]
    D --> E[ApplyAxisRules]
    E --> F["CalculateScene<br/>rp.Camera, rp.Scene, rp.PlotArea, rp.AxesLayout"]
    F --> G["PrepareGpuResources<br/>IPreparable: geometria só quando os dados mudam"]
    G --> H[RegenerateTicks]
    H --> I[RenderGridsBelowPlottables]
    I --> J["RenderPlottables<br/>opacos, depois transparentes"]
    J --> K[RenderGridsAbovePlottables]
    K --> L["RenderPanels<br/>eixos: linha, ticks, rótulos"]
    L --> M[RenderLegends]
    M --> N["RenderPlottablesLast<br/>IRenderLast: colorbar, anotações"]
    N --> O[RenderOrientationGizmo]
```

## RenderPack

O `RenderPack` é o que cada action e cada plottable recebe por quadro:

| Membro | O que é |
|---|---|
| `Plot` | o plot (para ler `CurrentHover`, `Axes`, etc.) |
| `Size` | tamanho em pixels do alvo |
| `Graphics` | o `IRenderBackend` (OpenGL, SVG, Skia...) — o equivalente ao `SKCanvas` do ScottPlot |
| `Primitives` | utilitários para desenhar linhas/pontos em lote |
| `Camera` | `CameraState` do quadro: posição, alvo, `Forward/Right/Up`, azimute, elevação, projeção |
| `Scene` | `SceneTransform`: view, projeção (com stretch), viewport, direção da luz |
| `PlotArea` | retângulo em pixels onde a caixa dos eixos é encaixada (sem as margens) |
| `AxesLayout` | quais faces da caixa ficam atrás (grade, painéis) e quais arestas recebem os eixos |
| `DrawText` | atalho para texto 2D |

### A câmera no RenderPack

Os eixos, a grade e qualquer plottable podem decidir o que desenhar pela posição da câmera. O `AxesLayout`
escolhe as faces de trás (a grade nunca cobre os dados) e as arestas da frente que recebem ticks e rótulos,
como no mplot3d/MATLAB. A mesma informação está disponível para plottables: `rp.Camera.IsFacing(...)`,
`DirectionToViewer(...)`, `IsCameraAbove`. Ao girar, os rótulos trocam de aresta automaticamente:

<img src="images/tests/octants.png" width="720">

## Coordenadas

```
dados ──DataToWorld──▶ caixa [-BoxAspect, +BoxAspect] ──View──▶ câmera ──Projection (+ stretch)──▶ clip ──▶ pixel
```

- Matrizes e vetores são do `System.Numerics` (`Matrix4x4`, `Vector3`, `Vector4`), na convenção de vetor-linha
  (`v' = v * M`); as projeções seguem o espaço de recorte do OpenGL (z em [−w, w]).
- `Axes3D.DataToWorld` é diagonal (translação + escala por eixo). Com `EqualScale`, a escala é a mesma nos
  três eixos.
- As normais vão para o mundo multiplicadas por `Axes.NormalScale` (o inverso da escala).
- Com `FillMode = StretchToFill` (padrão), uma matriz 2D depois da projeção estica a caixa projetada para
  ocupar a área do gráfico, como no MATLAB. Por isso tudo que projeta (render, rótulos, hit test, pan/zoom) usa
  o mesmo `SceneTransform`.
- A câmera é ortográfica por padrão (`Camera.Orthographic`).

## Geometria em cache (o "compilar" da GPU)

Display lists não existem no OpenGL core; o equivalente moderno é VAO/VBO, usado de forma sistemática:

1. Plottables implementam `IPreparable`. Em `Plottable3DBase`, `BuildGeometry()` monta `MeshData` **em
   unidades de dados** e só roda quando você chama `Invalidate()` (dados mudaram).
2. O `OpenGlBackend` compila cada `MeshData` em VAO/VBO e só reenvia quando `MeshData.Version` muda.
3. Pan, rotação e zoom só mudam a matriz `uMvp`: nenhuma conta por vértice na CPU.
4. A grade fica em `CachedGeometry` com uma `GeometryKey` (limites, ticks, octante da câmera).
5. Textos viram texturas em cache; por quadro só se projetam as posições.
6. Render sob demanda: o controle só redesenha quando uma interação pede.

Os backends de software (SVG, Skia) usam o mesmo `MeshData`, projetado na CPU no momento da exportação.
