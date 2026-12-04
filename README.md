# Plot3D

Biblioteca C# de plots 3D interativos com **OpenTK (OpenGL)**, com arquitetura e abstrações espelhadas no **ScottPlot 5**.

- C# 7.3 · .NET Framework 4.6.1 · Visual Studio 2017 (15.8+) ou mais novo
- SkiaSharp 2.88.9 (no 4.6.1 usa o assembly `lib\netstandard2.0`; o pacote não tem build específico para 4.6.1)
- OpenTK 3.3.3 + OpenTK.GLControl 3.3.3 (NuGet, `packages.config`)
- Backends plugáveis: **OpenGL** (interativo), **SVG** (sem dependências) e **Skia** (PNG/JPEG/PDF, opcional)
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
src/Plot3D            biblioteca (sem dependência de UI); backends OpenGL e SVG
src/Plot3D.WinForms   FormsPlot3D : GLControl, IPlotControl3D
src/Plot3D.Skia       SkiaBackend + plot.SavePng/SaveJpeg/SavePdf (SkiaSharp 2.88.9)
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

### Projeção

A câmera é **ortográfica por padrão** (`Camera.Orthographic = true`): distâncias e paralelas são preservadas,
como em gráficos técnicos. As vistas predefinidas só mudam a orientação, e o autozoom enquadra a caixa projetada.
Para perspectiva: `plot.Camera.Orthographic = false` (ou a tecla **P**).

### Coordenadas

dados → (`Axes3D.DataToWorld`: translação + escala por eixo) → caixa normalizada `[-BoxAspect, +BoxAspect]` →
view/projection da câmera → clip → pixel. Como `DataToWorld` é diagonal, as normais vão para o mundo
multiplicadas por `Axes.NormalScale`.

## Backends de renderização

Nenhum renderable chama OpenGL: tudo passa por `rp.Graphics` (`IRenderBackend`), o papel do `SKCanvas` no ScottPlot.

```
IRenderBackend   BeginFrame · Clear · Draw(MeshData, PrimitiveKind, toClip, DrawStyle) · DrawText · MeasureText · SetViewport
 ├─ OpenGlBackend              tela; cada MeshData vira VAO/VBO e só é reenviado quando muda de versão
 └─ SoftwareBackendBase        projeção na CPU + iluminação + algoritmo do pintor → Primitive2D
     ├─ SvgBackend             LINQ to XML (sem dependências)
     └─ SkiaBackend            Plot3D.Skia: PNG/JPEG (raster) e PDF (vetorial)
```

- `MeshData`: posições/cores/normais/índices em unidades de dados + `Version`. É o que os plottables produzem.
- `DrawStyle`: cor uniforme ou por vértice, iluminação, opacidade, `DepthMode` (Normal/ReadOnly/Disabled),
  `PushBack` (offset de polígono), forma/tamanho de marcador.

```csharp
plot.SaveSvg("plot.svg", 1200, 800);      // núcleo
plot.SavePng("plot.png", 1200, 800);      // Plot3D.Skia
plot.SavePdf("plot.pdf", 1200, 800);      // Plot3D.Skia
plot.Render(new MeuBackend(), 800, 600);  // qualquer IRenderBackend
```

Exportar não altera `Plot.LastRender`, então a interação na tela continua consistente.

### Antialiasing e transparência

| | OpenGL | SVG / Skia |
|---|---|---|
| Polígonos e linhas | MSAA (`new FormsPlot3D(samples)`, padrão 8); `GL_LINE_SMOOTH` sem MSAA | antialiasing do motor 2D; costuras entre triângulos opacos escondidas (`HideSeams`) |
| Marcadores | SDF no fragment shader com borda suavizada (`fwidth`/`smoothstep`) | círculos/polígonos/paths vetoriais |
| Texto | textura com cobertura (System.Drawing AntiAliasGridFit) | texto nativo do SVG / Skia |
| Transparência | plottables transparentes de trás para frente, sem escrever profundidade, **e triângulos de cada malha reordenados por profundidade a cada frame** (só o índice é reenviado; `SortTransparentTriangles`) | algoritmo do pintor triângulo a triângulo sobre a cena toda |

### Marcadores

Como no ScottPlot, o tamanho dos marcadores e a espessura do contorno são **em pixels de tela**: não mudam com
zoom nem rotação. Formas: `FilledCircle`, `OpenCircle`, `FilledSquare`, `OpenSquare`, `FilledDiamond`,
`OpenDiamond`, `FilledTriangleUp`, `OpenTriangleUp`, `Cross`, `Eks`. Qualquer plottable pode desenhar
marcadores (`IHasMarker`): `Scatter3D` nos pontos e `Surface3D` nos nós da malha
(`surface.ShowMarkers(MarkerShape.OpenCircle, 6)`, `MarkerEvery`, `MarkersUseColormap`).

### Hover (destaque sob o mouse)

Não existe interface de destaque: o estado do hover fica no `Plot` e cada plottable decide o que fazer com ele.

- `MouseMoveHover` (resposta padrão, removível): a cada movimento do mouse chama `plot.HoverAt(pixel)`, que faz hit test
  nos `IHitTestable` aceitos por `Filter` (todos, se `null`) e guarda o resultado em `plot.CurrentHover`. Só pede
  redesenho quando muda o elemento sob o cursor; botão pressionado ou saída do controle limpam o hover.
- `plot.HoverChanged` avisa a aplicação (tooltip, status...).
- No `Render`, o plottable consulta `rp.Plot.CurrentHover` (e o `Tag` que ele mesmo gravou no hit test) e se destaca
  como quiser. Os plottables prontos fazem isso com `IsHighlightEnabled`, `HighlightTarget` (elemento ou objeto
  inteiro) e `HighlightColor`.

```csharp
sphere.IsHighlightEnabled = true;                       // contorna o quadrilátero sob o mouse
helix.IsHighlightEnabled = true;
helix.HighlightTarget = HighlightTarget.Plottable;      // destaca a linha inteira
var hover = formsPlot.UserInputProcessor.UserActionResponses.OfType<MouseMoveHover>().First();
hover.Filter = p => p is ParametricSurface3D;           // só superfícies participam
```

## Desempenho: geometria "compilada" na GPU

Display lists (`glNewList`) não existem no core profile; o equivalente moderno é VAO/VBO, e a biblioteca
usa isso de forma sistemática:

- **Plottables** implementam `IPreparable`. A action `PrepareGpuResources` chama `Prepare(rp)` só quando os
  dados mudaram (`Invalidate()`), e o `Plottable3DBase` monta o `MeshData` em `BuildGeometry`, **em unidades de
  dados**. O `OpenGlBackend` compila cada `MeshData` em VAO/VBO e só reenvia quando a versão muda. Mudar a câmera ou os limites dos eixos só muda o uniform `uMvp = DataToWorld · View · Projection`.
  Pan, rotação e zoom não fazem nenhuma conta por vértice na CPU.
- **Grade e painéis** (`DefaultGrid3D`) ficam em `CachedGeometry` com uma `GeometryKey` (limites, ticks e octante da
  câmera); só são reconstruídos quando o ponto de vista troca de lado da caixa ou os ticks mudam.
- **Textos** viram texturas em cache (`LabelRenderer`); por frame, só as posições de ~30 rótulos são projetadas.
- **Render sob demanda**: o controle só redesenha quando uma interação pede (`ResponseInfo.RefreshNeeded`).

Para plottables próprios: herde de `Plottable3DBase`, preencha `MeshData` em `BuildGeometry` e, em `Render`,
chame `rp.Graphics.Draw(mesh, kind, Axes.DataToClip, style)`. O mesmo código serve para OpenGL, SVG e Skia.

## Interação padrão (`UserInputProcessor.DefaultResponses`)

| Entrada | Ação |
|---|---|
| Arrastar com o botão esquerdo | girar (azimute/elevação) |
| Arrastar com o botão do meio, ou Shift + esquerdo | pan 1:1 (o ponto agarrado fica sob o cursor) |
| Roda do mouse | zoom mantendo fixo o ponto sob o cursor |
| Arrastar com o botão direito | zoom contínuo em torno do ponto clicado |
| Duplo clique, ou tecla **A** | autoscale (limites a partir dos dados) + autozoom |
| **F** | autozoom (reenquadra a câmera, mantém a rotação) |
| **R** / Home | reset da vista |
| **0 / 1 / 2 / 3** | isométrica / XY / XZ / YZ |
| **P** | alterna ortográfica (padrão) ↔ perspectiva |
| Clique | seleciona o elemento mais próximo (Ctrl = adiciona); **Esc** limpa |
| Mover o mouse | hover: `plot.CurrentHover` + destaque nos plottables que quiserem |

## Pendências conhecidas

- OpenGL: linhas com largura > 1 px dependem do driver (core profile); a solução robusta é expandir em quads.
- OpenGL: point sprites somem quando o centro sai da viewport, e o tamanho máximo depende do driver (`GL_POINT_SIZE_RANGE`).
- SVG/Skia: o algoritmo do pintor pode errar a ordem de triângulos que se interpenetram (não há z-buffer).
- Hit test é O(n) em pixels; para nuvens grandes, usar uma grade espacial ou picking na GPU.
- Os vértices vão para a GPU como `float` em coordenadas de dados; dados com offset grande (ex.: 1e6 ± 1)
  perdem precisão. A correção é subtrair o centro em `double` antes do upload.
- Por enquanto só os eixos padrão desenham painéis; eixos secundários funcionam para transformação e autoscale.
- Controle WPF (via `WindowsFormsHost` ou GLWpfControl).
