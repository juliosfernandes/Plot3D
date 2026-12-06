# Plot3D

**Gráficos 3D interativos para C#**, sobre OpenTK (OpenGL), com as abstrações do **ScottPlot 5**: `plot.Add.*`,
plottables, eixos que não são plottables, render actions, `RenderPack` e `UserInputProcessor`. O mesmo código
desenha na tela e exporta para **SVG**, **PNG**, **JPEG** e **PDF**.

<table>
<tr>
<td><a href="docs/cookbook/axes.md#axes-matlab-style"><img src="docs/images/cookbook/axes-matlab-style.png" width="270"></a></td>
<td><a href="docs/cookbook/parametric.md#parametric-teapot"><img src="docs/images/cookbook/parametric-teapot.png" width="270"></a></td>
<td><a href="docs/cookbook/cfd.md#cfd-wing-pressure"><img src="docs/images/cookbook/cfd-wing-pressure.png" width="270"></a></td>
</tr>
<tr>
<td><a href="docs/cookbook/custom.md#custom-vortex-quiver"><img src="docs/images/cookbook/custom-vortex-quiver.png" width="270"></a></td>
<td><a href="docs/cookbook/scatter.md#scatter-lorenz"><img src="docs/images/cookbook/scatter-lorenz.png" width="270"></a></td>
<td><a href="docs/cookbook/trisurface.md#trisurface-scattered-measurements"><img src="docs/images/cookbook/trisurface-scattered-measurements.png" width="270"></a></td>
</tr>
<tr>
<td><a href="docs/cookbook/cfd.md#cfd-transparent-layers"><img src="docs/images/cookbook/cfd-transparent-layers.png" width="270"></a></td>
<td><a href="docs/cookbook/parametric.md#parametric-color-values"><img src="docs/images/cookbook/parametric-color-values.png" width="270"></a></td>
<td><a href="docs/cookbook/parametric.md#parametric-torus"><img src="docs/images/cookbook/parametric-torus.png" width="270"></a></td>
</tr>
</table>

<sub>Cada figura é gerada pelo código da receita correspondente, a cada commit, pelos testes de render. Clique para ver o código.</sub>

## Figuras sem Windows Forms

O núcleo não depende de janela nem de OpenGL: um aplicativo de console, um serviço web ou um job em lote monta o
`Plot` e exporta. É assim que o CI gera todas as figuras desta página.

```csharp
var plot = new Plot();                                    // nenhum controle, nenhuma janela
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
plot.Add.Colorbar(surface, "z");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Title("peaks(49)");

plot.SaveSvg("peaks.svg", 1000, 750);                     // só Plot3D
plot.SavePng("peaks.png", 1000, 750);                     // Plot3D.Skia
plot.SavePdf("peaks.pdf", 1000, 750);
byte[] png = plot.GetPngBytes(800, 600);                  // em memória (ex.: resposta HTTP)

plot.Axes.FillMode = AxesFillMode.Cube;                   // quadros para vídeo, enquadramento fixo
plot.AutoZoom();
for (int frame = 0; frame < 72; frame++)
{
    plot.Camera.Azimuth = -60 + 5 * frame;
    plot.SavePng(string.Format("frame_{0:00}.png", frame), 800, 600);
}
```

<img src="docs/images/headless/peaks.gif" width="480">

Mais em [Figuras sem interface](docs/headless.md): console, varredura de parâmetros, serviço web e testes.

## Destaques

- **API no estilo ScottPlot 5**: `plot.Add.Function`, `Surface`, `ParametricSurface`, `Sphere`, `TriSurface`,
  `Scatter`, `Colorbar`, `Annotation`, `Text`, `PlaneText`; `plot.Axes`, `plot.Legend`, `plot.Title()`.
- **Eixos como no MATLAB**: ticks para dentro/fora/ambos, comprimento normalizado, ticks e grades menores,
  linhas tracejadas, box, rótulos posicionados pela câmera, colorbar; estilo matplotlib também.
- **Preencher a janela** (stretch-to-fill) ou **caixa cúbica**, **escala igual** e **sem eixos** para geometria e CFD.
- **Iluminação** configurável: luz presa à câmera (camlight) ou fixa na cena, ambiente e `IsLit` por superfície.
- **Sem interface**: SVG, PNG, JPEG e PDF num console, serviço ou teste, sem Windows Forms nem OpenGL.
- **Interação**: girar, pan 1:1 e zoom no cursor exatos, autoscale, vistas, seleção, hover e hit test com oclusão.
- **Backends plugáveis**: OpenGL (VAO/VBO em cache: girar não refaz geometria), SVG (sem dependências) e
  Skia (PNG/JPEG/PDF). Cores suaves por vértice, transparência ordenada, marcadores em pixels de tela.
- **Plottables customizados** com poucas linhas, herdando de `Plottable3DBase`.
- C# 7.3 · .NET Framework 4.6.1 (núcleo também netstandard2.0) · Visual Studio 2017 (inclusive Express) · OpenTK 3.3.3 só no OpenGL/WinForms · SkiaSharp 2.88.9 (opcional).

## Exemplo

```csharp
var formsPlot = new FormsPlot3D { Dock = DockStyle.Fill };   // controle WinForms
Controls.Add(formsPlot);
Plot plot = formsPlot.Plot;

var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);   // peaks do MATLAB (Plot3D.Examples)
surface.ShowEdges = true;
plot.Add.Colorbar(surface, "z");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x", "y", "z");
plot.Title("peaks(49)");

plot.SaveSvg("peaks.svg", 1000, 750);
plot.SavePng("peaks.png", 1000, 750);   // Plot3D.Skia
```

<img src="docs/images/cookbook/axes-matlab-style.png" width="560">

## Documentação

| | |
|---|---|
| [**Primeiros passos**](docs/getting-started.md) | requisitos, projetos, controle WinForms, primeiro gráfico, salvar arquivos |
| [**Figuras sem interface**](docs/headless.md) | console, lote, quadros de vídeo, serviço web e testes, sem Windows Forms |
| [**Cookbook**](docs/cookbook/README.md) | 54 receitas com código e figura, em 12 categorias |
| [Arquitetura](docs/architecture.md) | correspondência com o ScottPlot 5, pipeline, `RenderPack`, câmera, coordenadas, cache de geometria |
| [Plottables](docs/plottables.md) | catálogo dos plottables prontos |
| [Eixos](docs/axes.md) | estilos, ticks, grades, limites, proporções, legenda, colorbar |
| [Iluminação](docs/lighting.md) | luz presa à câmera ou fixa na cena, ambiente, superfícies sem luz |
| [Interação](docs/interaction.md) | mouse/teclado, pan e zoom exatos, hit test, seleção, hover |
| [Renderização e exportação](docs/rendering.md) | backends, SVG/PNG/PDF, antialiasing, transparência, marcadores, textos |
| [Plottables customizados](docs/custom-plottables.md) | passo a passo com o exemplo `Quiver3D` |
| [CFD e geometria](docs/cfd.md) | escala preservada, cor por campo escalar, malhas de painéis |
| [Roadmap](docs/roadmap.md) | OpenGL separado; Linux, macOS, WPF nativo, Avalonia, Blazor e MAUI |

### Cookbook por categoria

<table>
<tr>
<td align="center"><a href="docs/cookbook/quickstart.md"><img src="docs/images/cookbook/quickstart-combined.png" width="200"><br>Primeiros passos</a></td>
<td align="center"><a href="docs/cookbook/surfaces.md"><img src="docs/images/cookbook/surfaces-jet-with-edges.png" width="200"><br>Superfícies</a></td>
<td align="center"><a href="docs/cookbook/parametric.md"><img src="docs/images/cookbook/parametric-vase.png" width="200"><br>Paramétricas</a></td>
<td align="center"><a href="docs/cookbook/trisurface.md"><img src="docs/images/cookbook/trisurface-explicit-triangles.png" width="200"><br>Malhas de triângulos</a></td>
</tr>
<tr>
<td align="center"><a href="docs/cookbook/scatter.md"><img src="docs/images/cookbook/scatter-two-clusters.png" width="200"><br>Pontos e linhas</a></td>
<td align="center"><a href="docs/cookbook/axes.md"><img src="docs/images/cookbook/axes-minor-ticks-and-grid.png" width="200"><br>Eixos e grades</a></td>
<td align="center"><a href="docs/cookbook/camera.md"><img src="docs/images/cookbook/camera-top-view.png" width="200"><br>Câmera e vistas</a></td>
<td align="center"><a href="docs/cookbook/text.md"><img src="docs/images/cookbook/text-plane-text.png" width="200"><br>Textos</a></td>
</tr>
<tr>
<td align="center"><a href="docs/cookbook/legend-colorbar.md"><img src="docs/images/cookbook/legend-colorbar-colorbar.png" width="200"><br>Legenda e colorbar</a></td>
<td align="center"><a href="docs/cookbook/custom.md"><img src="docs/images/cookbook/custom-vortex-quiver.png" width="200"><br>Plottables customizados</a></td>
<td align="center"><a href="docs/cookbook/cfd.md"><img src="docs/images/cookbook/cfd-panel-body.png" width="200"><br>CFD e geometria</a></td>
<td align="center"><a href="docs/cookbook/lighting.md"><img src="docs/images/cookbook/lighting-fixed-in-scene.png" width="200"><br>Iluminação</a></td>
</tr>
</table>

## Estrutura

```
src/Plot3D               núcleo: Plot, plottables, eixos, render actions, SVG (net461 + netstandard2.0, sem dependências)
src/Plot3D.OpenGL        backend OpenGL (GPU)
src/Plot3D.WinForms      FormsPlot3D (GLControl)
src/Plot3D.Skia          PNG/JPEG/PDF com SkiaSharp
examples/Plot3D.Examples receitas do cookbook + Quiver3D (plottable customizado)
demo/Plot3D.Demo         aplicativo com todas as receitas no menu Exemplos
tests/Plot3D.RenderTests testes de render e verificações numéricas (geram as figuras da documentação)
tools/                   gen_csproj.py, make_docs.py
```

## Criando um plottable

```csharp
public class Quiver3D : Plottable3DBase, IHitTestable, ISelectable, IHasColorAxis
{
    public override AxisLimits3D GetAxisLimits() { ... }          // autoscale
    protected override void BuildGeometry() { ... }               // MeshData em unidades de dados, só quando os dados mudam
    public override void Render(RenderPack rp)                    // cada quadro: OpenGL, SVG, Skia e PDF
    {
        Prepare(rp);
        rp.Graphics.Draw(arrows, PrimitiveKind.Lines, Axes.DataToClip, new DrawStyle { LineWidth = 1.5f });
        RenderInteractionOverlays(rp);
    }
    public HitTestResult HitTest(Pixel pixel, float tolerancePx) { return HitTestElements(pixel, tolerancePx, origins.Length); }
    protected override Coordinates3D GetElementCoordinates(int index) { return origins[index]; }
}
```

Guia completo em [Plottables customizados](docs/custom-plottables.md).

## Gerando a documentação

```
tests\Plot3D.RenderTests\bin\Release\Plot3D.RenderTests.exe render-output
python tools/make_docs.py render-output
```

O CI (GitHub Actions) compila a solução, roda os testes de render e as verificações numéricas a cada push.
