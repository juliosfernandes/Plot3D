# Plot3D

Biblioteca C# de plots 3D interativos com **OpenTK (OpenGL)**, com arquitetura e abstrações espelhadas no **ScottPlot 5**.

- C# 7.3 · .NET Framework 4.7.2 · Visual Studio 2017 (15.8+) ou mais novo
- OpenTK 3.3.3 + OpenTK.GLControl 3.3.3 (NuGet, `packages.config`)
- Host WinForms (`FormsPlot3D`); OpenGL 3.3

```csharp
var formsPlot = new FormsPlot3D { Dock = DockStyle.Fill };
Plot plot = formsPlot.Plot;

var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -5, 5, -5, 5);
surface.ShowWireframe = true;

var scatter = plot.Add.Scatter(xs, ys, zs);
scatter.Colormap = new Jet();
scatter.LegendText = "Trajetória";

plot.Axes.SetLabels("X [m]", "Y [m]", "Z [m]");
plot.Legend.IsVisible = true;
```

## Estrutura

```
Plot3D.sln
src/Plot3D            biblioteca (sem dependência de UI)
src/Plot3D.WinForms   FormsPlot3D : GLControl, IPlotControl3D
demo/Plot3D.Demo      exemplo WinForms
```

## Mapa ScottPlot 5 → Plot3D

| ScottPlot 5 | Plot3D |
|---|---|
| `Plot` (`Add`, `Axes`, `Legend`, `RenderManager`, `PlottableList`) | `Plot` (mesmos membros + `Camera`) |
| `IPlottable { IsVisible, Axes, LegendItems, GetAxisLimits(), Render(rp) }` | `IPlottable3D` (idem, com `AxisLimits3D`) |
| `IAxes { XAxis, YAxis, DataRect, GetPixel() }` / `Axes` | `IAxes3D { XAxis, YAxis, ZAxis, Scene, DataToClip, TryGetPixel() }` / `Axes3D` |
| `IAxis : IPanel` (`Range`, `Label`, `TickGenerator`, `FrameLineStyle`) | `IAxis3D : IPanel3D` / `XAxis3D`, `YAxis3D`, `ZAxis3D` |
| `IPanel.Render(rp, size, offset)` | `IPanel3D.Render(rp, axes, layout)` |
| `IGrid` / `DefaultGrid` | `IGrid3D` / `DefaultGrid3D` (painéis de fundo + linhas) |
| `AxisManager` (`AutoScale`, `SetLimits`, `Rules`, `AutoScaler`) | `AxisManager3D` |
| `IAutoScaler` / `FractionalAutoScaler` | `IAutoScaler` / `FractionalAutoScaler3D` |
| `IAxisRule`, `IManagesAxisLimits`, `IRenderLast` | idem |
| `ITickGenerator { Ticks, Regenerate() }` / `NumericAutomatic` | idem (3D) |
| `IHasLine`, `IHasMarker`, `IHasLegendText`, `LineStyle`, `MarkerStyle` | idem |
| `LegendItem`, `Legend` | idem |
| `IRenderAction`, `RenderPack`, `RenderManager` | idem |
| `IPlotControl` | `IPlotControl3D` |
| `UserInputProcessor`, `IUserAction`, `IUserActionResponse`, `ResponseInfo`, `KeyboardState` | idem |
| `IGetNearest` | `IHitTestable` + `ISelectable` |
| `DataRect` (retângulo de pixels por frame) | `SceneTransform` (câmera + viewport por frame) |

Adições próprias do 3D: `Camera`, `CameraState` (`rp.Camera`), `SceneTransform`, `AxesLayout` (`rp.AxesLayout`),
`ITransparent`, `IGpuResource` e o gizmo de orientação.

## Pipeline (`RenderManager.RenderActions`)

```
ClearCanvas
ReplaceNullAxesWithDefaults      plottables com Axes.XAxis == null recebem os eixos padrão
AutoScaleUnsetAxes
ExecutePlottableAxisManagers     IManagesAxisLimits
ApplyAxisRules                   IAxisRule
CalculateScene                   rp.Camera, rp.Scene, rp.AxesLayout; atribui Scene aos Axes
PrepareGpuResources              IPreparable: sobe geometria só se os dados mudaram
RegenerateTicks
RenderGridsBelowPlottables       IGrid3D (painéis de fundo + grade)
RenderPlottables                 opacos, depois transparentes (de trás para frente)
RenderGridsAbovePlottables
RenderPanels                     IAxis3D: linha do eixo, ticks e título
RenderLegends
RenderPlottablesLast             IRenderLast
RenderOrientationGizmo
```

Os eixos não são plottables: são estado (`IAxis3D`) desenhado pela action `RenderPanels`. Os plottables são
desenhados *dentro* dos eixos, em unidades de dados, via `Axes.DataToClip`.

### Dependência da câmera

`rp.Camera` (`CameraState`) traz posição, alvo, `Forward/Right/Up`, azimute, elevação e projeção do frame.
`rp.AxesLayout` usa isso para escolher **quais faces ficam atrás** (painéis e grade, nunca escondem os dados)
e **quais arestas ficam na frente** (eixos com rótulos), como no mplot3d. Qualquer renderable pode usar
`rp.Camera.IsFacing(...)`, `DirectionToViewer(...)` ou as flags `IsCameraAbove`/`IsCameraOnPositiveX`.

### Coordenadas

dados → (`Axes3D.DataToWorld`: translação + escala por eixo) → caixa normalizada `[-BoxAspect, +BoxAspect]` →
view/projection da câmera → clip → pixel. Como `DataToWorld` é diagonal, as normais vão para o mundo
multiplicadas por `Axes.NormalScale`.

## Desempenho: geometria "compilada" na GPU

Display lists (`glNewList`) não existem no core profile; o equivalente moderno é VAO/VBO, e a biblioteca
usa isso de forma sistemática:

- **Plottables** implementam `IPreparable`. A action `PrepareGpuResources` chama `Prepare(rp)` só quando os
  dados mudaram (`Invalidate()`), e o `Plottable3DBase` sobe os vértices em `UploadGeometry`, **em unidades de
  dados**. Mudar a câmera ou os limites dos eixos só muda o uniform `uMvp = DataToWorld · View · Projection`.
  Pan, rotação e zoom não fazem nenhuma conta por vértice na CPU.
- **Grade e painéis** (`DefaultGrid3D`) ficam em `CachedMesh` com uma `GeometryKey` (limites, ticks e octante da
  câmera); só são reconstruídos quando o ponto de vista troca de lado da caixa ou os ticks mudam.
- **Textos** viram texturas em cache (`LabelRenderer`); por frame, só as posições de ~30 rótulos são projetadas.
- **Render sob demanda**: o controle só redesenha quando uma interação pede (`ResponseInfo.RefreshNeeded`).

Para plottables próprios: herde de `Plottable3DBase`, monte os buffers em `UploadGeometry` e, em `Render`,
apenas `shader.Set("uMvp", Axes.DataToClip)` + `mesh.Draw(...)`.

## Interação padrão (`UserInputProcessor.DefaultResponses`)

| Entrada | Ação |
|---|---|
| Arrastar com o botão esquerdo | girar (azimute/elevação) |
| Arrastar com o botão direito, ou Shift + esquerdo | pan |
| Roda / arrastar com o botão do meio | zoom |
| Duplo clique, ou tecla **A** | autoscale (limites a partir dos dados) + autozoom |
| **F** | autozoom (reenquadra a câmera, mantém a rotação) |
| **R** / Home | reset da vista |
| **0 / 1 / 2 / 3** | isométrica / XY / XZ / YZ |
| **P** | perspectiva ↔ ortográfica |
| Clique | seleciona o ponto mais próximo (Ctrl = adiciona); **Esc** limpa |

## Pendências conhecidas

- Linhas com largura > 1 px dependem do driver (core profile); a solução robusta é expandir em quads no shader.
- Hit test é O(n) em pixels; para nuvens grandes, usar uma grade espacial ou picking na GPU.
- Os vértices vão para a GPU como `float` em coordenadas de dados; dados com offset grande (ex.: 1e6 ± 1)
  perdem precisão. A correção é subtrair o centro em `double` antes do upload.
- Por enquanto só os eixos padrão desenham painéis; eixos secundários funcionam para transformação e autoscale.
- Controle WPF (via `WindowsFormsHost` ou GLWpfControl).
