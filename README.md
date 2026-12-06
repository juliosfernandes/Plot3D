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
| [**Cookbook**](docs/cookbook/README.md) | 67 receitas com código e figura, em 13 categorias |
| [Arquitetura](docs/architecture.md) | correspondência com o ScottPlot 5, pipeline, `RenderPack`, câmera, coordenadas, cache de geometria |
| [Plottables](docs/plottables.md) | catálogo dos plottables prontos |
| [Eixos](docs/axes.md) | estilos, ticks, grades, limites, proporções, legenda, colorbar |
| [Iluminação](docs/lighting.md) | luz presa à câmera ou fixa na cena, ambiente, superfícies sem luz |
| [Interação](docs/interaction.md) | mouse/teclado, pan e zoom exatos, hit test, seleção, hover |
| [Renderização e exportação](docs/rendering.md) | backends, SVG/PNG/PDF, antialiasing, transparência, marcadores, textos |
| [Plottables customizados](docs/custom-plottables.md) | passo a passo com o exemplo `Quiver3D` |
| [CFD e geometria](docs/cfd.md) | escala preservada, cor por campo escalar, malhas de painéis |
| [Roadmap](docs/roadmap.md) | OpenGL separado; Linux, macOS, WPF nativo, Avalonia, Blazor e MAUI |

### Cookbook completo

<!-- cookbook:begin -->
67 receitas em 13 categorias; clique numa figura para ver o código.

**[Primeiros passos](docs/cookbook/quickstart.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-surface-from-function"><img src="docs/images/cookbook/quickstart-surface-from-function.png" width="200" alt="Superfície a partir de uma função"><br><sub>Superfície a partir de uma função</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-line"><img src="docs/images/cookbook/quickstart-line.png" width="200" alt="Linha 3D"><br><sub>Linha 3D</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-point-cloud"><img src="docs/images/cookbook/quickstart-point-cloud.png" width="200" alt="Nuvem de pontos"><br><sub>Nuvem de pontos</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/quickstart.md#quickstart-combined"><img src="docs/images/cookbook/quickstart-combined.png" width="200" alt="Vários plottables, rótulos e legenda"><br><sub>Vários plottables, rótulos e legenda</sub></a></td></tr>
</table>

**[Superfícies z = f(x, y)](docs/cookbook/surfaces.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-colormap"><img src="docs/images/cookbook/surfaces-colormap.png" width="200" alt="Colormap"><br><sub>Colormap</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-jet-with-edges"><img src="docs/images/cookbook/surfaces-jet-with-edges.png" width="200" alt="Jet com arestas"><br><sub>Jet com arestas</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-solid-color"><img src="docs/images/cookbook/surfaces-solid-color.png" width="200" alt="Cor sólida"><br><sub>Cor sólida</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-explicit-grid"><img src="docs/images/cookbook/surfaces-explicit-grid.png" width="200" alt="Grade explícita"><br><sub>Grade explícita</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-markers"><img src="docs/images/cookbook/surfaces-markers.png" width="200" alt="Marcadores nos nós"><br><sub>Marcadores nos nós</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-transparency"><img src="docs/images/cookbook/surfaces-transparency.png" width="200" alt="Transparência"><br><sub>Transparência</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-colormap-range"><img src="docs/images/cookbook/surfaces-colormap-range.png" width="200" alt="Faixa fixa do colormap"><br><sub>Faixa fixa do colormap</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/surfaces.md#surfaces-holes"><img src="docs/images/cookbook/surfaces-holes.png" width="200" alt="Buracos com NaN"><br><sub>Buracos com NaN</sub></a></td></tr>
</table>

**[Superfícies paramétricas](docs/cookbook/parametric.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-sphere"><img src="docs/images/cookbook/parametric-sphere.png" width="200" alt="Esfera"><br><sub>Esfera</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-torus"><img src="docs/images/cookbook/parametric-torus.png" width="200" alt="Toro"><br><sub>Toro</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-mobius"><img src="docs/images/cookbook/parametric-mobius.png" width="200" alt="Faixa de Möbius"><br><sub>Faixa de Möbius</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-color-values"><img src="docs/images/cookbook/parametric-color-values.png" width="200" alt="Cor por um escalar"><br><sub>Cor por um escalar</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-teapot"><img src="docs/images/cookbook/parametric-teapot.png" width="200" alt="Bule de Utah"><br><sub>Bule de Utah</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/parametric.md#parametric-vase"><img src="docs/images/cookbook/parametric-vase.png" width="200" alt="Vaso (superfície de revolução com Shapes.Revolve)"><br><sub>Vaso (superfície de revolução com Shapes.Revolve)</sub></a></td></tr>
</table>

**[Malhas de triângulos](docs/cookbook/trisurface.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/trisurface.md#trisurface-scattered-measurements"><img src="docs/images/cookbook/trisurface-scattered-measurements.png" width="200" alt="Medições dispersas + Delaunay"><br><sub>Medições dispersas + Delaunay</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/trisurface.md#trisurface-explicit-triangles"><img src="docs/images/cookbook/trisurface-explicit-triangles.png" width="200" alt="Triângulos explícitos"><br><sub>Triângulos explícitos</sub></a></td></tr>
</table>

**[Pontos e linhas](docs/cookbook/scatter.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/scatter.md#scatter-marker-shapes"><img src="docs/images/cookbook/scatter-marker-shapes.png" width="200" alt="Formas de marcador"><br><sub>Formas de marcador</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/scatter.md#scatter-lorenz"><img src="docs/images/cookbook/scatter-lorenz.png" width="200" alt="Linha colorida pelo tempo: atrator de Lorenz"><br><sub>Linha colorida pelo tempo: atrator de Lorenz</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/scatter.md#scatter-two-clusters"><img src="docs/images/cookbook/scatter-two-clusters.png" width="200" alt="Duas nuvens com legenda"><br><sub>Duas nuvens com legenda</sub></a></td></tr>
</table>

**[Eixos, ticks e grades](docs/cookbook/axes.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-matlab-style"><img src="docs/images/cookbook/axes-matlab-style.png" width="200" alt="Estilo MATLAB"><br><sub>Estilo MATLAB</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-matplotlib-style"><img src="docs/images/cookbook/axes-matplotlib-style.png" width="200" alt="Estilo matplotlib"><br><sub>Estilo matplotlib</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-minor-ticks-and-grid"><img src="docs/images/cookbook/axes-minor-ticks-and-grid.png" width="200" alt="Ticks menores e grade menor"><br><sub>Ticks menores e grade menor</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-ticks-in-dashed-grid"><img src="docs/images/cookbook/axes-ticks-in-dashed-grid.png" width="200" alt="Ticks para dentro, longos, grade tracejada"><br><sub>Ticks para dentro, longos, grade tracejada</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-full-box"><img src="docs/images/cookbook/axes-full-box.png" width="200" alt="Box completo, ticks nos dois lados"><br><sub>Box completo, ticks nos dois lados</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-selective-grid"><img src="docs/images/cookbook/axes-selective-grid.png" width="200" alt="Grade só em alguns eixos"><br><sub>Grade só em alguns eixos</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-limits-and-labels"><img src="docs/images/cookbook/axes-limits-and-labels.png" width="200" alt="Limites e rótulos"><br><sub>Limites e rótulos</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-equal-scale"><img src="docs/images/cookbook/axes-equal-scale.png" width="200" alt="Escala igual"><br><sub>Escala igual</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/axes.md#axes-frameless"><img src="docs/images/cookbook/axes-frameless.png" width="200" alt="Sem eixos"><br><sub>Sem eixos</sub></a></td></tr>
</table>

**[Câmera e vistas](docs/cookbook/camera.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-top-view"><img src="docs/images/cookbook/camera-top-view.png" width="200" alt="Vista de cima (XY)"><br><sub>Vista de cima (XY)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-side-view"><img src="docs/images/cookbook/camera-side-view.png" width="200" alt="Vista lateral (XZ)"><br><sub>Vista lateral (XZ)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-from-below"><img src="docs/images/cookbook/camera-from-below.png" width="200" alt="Octante (azimute e elevação)"><br><sub>Octante (azimute e elevação)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-perspective"><img src="docs/images/cookbook/camera-perspective.png" width="200" alt="Perspectiva"><br><sub>Perspectiva</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/camera.md#camera-cube-box"><img src="docs/images/cookbook/camera-cube-box.png" width="200" alt="Caixa cúbica"><br><sub>Caixa cúbica</sub></a></td></tr>
</table>

**[Iluminação](docs/cookbook/lighting.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-default"><img src="docs/images/cookbook/lighting-default.png" width="200" alt="Luz padrão (camlight right)"><br><sub>Luz padrão (camlight right)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-headlight"><img src="docs/images/cookbook/lighting-headlight.png" width="200" alt="Farol (headlight)"><br><sub>Farol (headlight)</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-grazing"><img src="docs/images/cookbook/lighting-grazing.png" width="200" alt="Luz rasante"><br><sub>Luz rasante</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-fixed-in-scene"><img src="docs/images/cookbook/lighting-fixed-in-scene.png" width="200" alt="Luz fixa na cena"><br><sub>Luz fixa na cena</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-ambient"><img src="docs/images/cookbook/lighting-ambient.png" width="200" alt="Luz ambiente"><br><sub>Luz ambiente</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-unlit"><img src="docs/images/cookbook/lighting-unlit.png" width="200" alt="Sem iluminação"><br><sub>Sem iluminação</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/lighting.md#lighting-colormap-lit-vs-unlit"><img src="docs/images/cookbook/lighting-colormap-lit-vs-unlit.png" width="200" alt="Colormap com e sem luz"><br><sub>Colormap com e sem luz</sub></a></td></tr>
</table>

**[Textos](docs/cookbook/text.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/text.md#text-annotations"><img src="docs/images/cookbook/text-annotations.png" width="200" alt="Título e anotações nos cantos"><br><sub>Título e anotações nos cantos</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/text.md#text-point-labels"><img src="docs/images/cookbook/text-point-labels.png" width="200" alt="Rótulos em pontos 3D"><br><sub>Rótulos em pontos 3D</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/text.md#text-plane-text"><img src="docs/images/cookbook/text-plane-text.png" width="200" alt="Texto em planos 3D"><br><sub>Texto em planos 3D</sub></a></td></tr>
</table>

**[Legenda e colorbar](docs/cookbook/legend-colorbar.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/legend-colorbar.md#legend-colorbar-legend"><img src="docs/images/cookbook/legend-colorbar-legend.png" width="200" alt="Legenda"><br><sub>Legenda</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/legend-colorbar.md#legend-colorbar-colorbar"><img src="docs/images/cookbook/legend-colorbar-colorbar.png" width="200" alt="Colorbar com título"><br><sub>Colorbar com título</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/legend-colorbar.md#legend-colorbar-colorbar-for-line"><img src="docs/images/cookbook/legend-colorbar-colorbar-for-line.png" width="200" alt="Colorbar de uma linha"><br><sub>Colorbar de uma linha</sub></a></td></tr>
</table>

**[Plottables customizados](docs/cookbook/custom.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-vortex-quiver"><img src="docs/images/cookbook/custom-vortex-quiver.png" width="200" alt="Quiver3D: campo de velocidade de um vórtice"><br><sub>Quiver3D: campo de velocidade de um vórtice</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-biot-savart-pixels"><img src="docs/images/cookbook/custom-biot-savart-pixels.png" width="200" alt="Vórtice de Biot–Savart: setas em pixels"><br><sub>Vórtice de Biot–Savart: setas em pixels</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-biot-savart-data"><img src="docs/images/cookbook/custom-biot-savart-data.png" width="200" alt="Vórtice de Biot–Savart: setas na escala do modelo"><br><sub>Vórtice de Biot–Savart: setas na escala do modelo</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-bubbles"><img src="docs/images/cookbook/custom-bubbles.png" width="200" alt="Bolhas 5D: x, y, z, cor e tamanho"><br><sub>Bolhas 5D: x, y, z, cor e tamanho</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/custom.md#custom-biot-savart-pixels-by-magnitude"><img src="docs/images/cookbook/custom-biot-savart-pixels-by-magnitude.png" width="200" alt="Vórtice de Biot–Savart: pixels proporcionais a |u|"><br><sub>Vórtice de Biot–Savart: pixels proporcionais a |u|</sub></a></td></tr>
</table>

**[CFD e geometria](docs/cookbook/cfd.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/cfd.md#cfd-wing-pressure"><img src="docs/images/cookbook/cfd-wing-pressure.png" width="200" alt="Asa NACA 0012 com Cp"><br><sub>Asa NACA 0012 com Cp</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/cfd.md#cfd-panel-body"><img src="docs/images/cookbook/cfd-panel-body.png" width="200" alt="Corpo com malha de painéis"><br><sub>Corpo com malha de painéis</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/cfd.md#cfd-transparent-layers"><img src="docs/images/cookbook/cfd-transparent-layers.png" width="200" alt="Camadas transparentes"><br><sub>Camadas transparentes</sub></a></td></tr>
</table>

**[Funções digitadas](docs/cookbook/expression.md)**

<table>
<tr><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-sombrero"><img src="docs/images/cookbook/expression-sombrero.png" width="200" alt="Sombrero"><br><sub>Sombrero</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-interference"><img src="docs/images/cookbook/expression-interference.png" width="200" alt="Interferência de duas fontes"><br><sub>Interferência de duas fontes</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-spiral"><img src="docs/images/cookbook/expression-spiral.png" width="200" alt="Espiral de três braços"><br><sub>Espiral de três braços</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-ackley"><img src="docs/images/cookbook/expression-ackley.png" width="200" alt="Função de Ackley"><br><sub>Função de Ackley</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-rastrigin"><img src="docs/images/cookbook/expression-rastrigin.png" width="200" alt="Função de Rastrigin"><br><sub>Função de Rastrigin</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-himmelblau"><img src="docs/images/cookbook/expression-himmelblau.png" width="200" alt="Função de Himmelblau"><br><sub>Função de Himmelblau</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-monkey-saddle"><img src="docs/images/cookbook/expression-monkey-saddle.png" width="200" alt="Sela de macaco"><br><sub>Sela de macaco</sub></a></td><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-rose"><img src="docs/images/cookbook/expression-rose.png" width="200" alt="Rosácea polar"><br><sub>Rosácea polar</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="docs/cookbook/expression.md#expression-dunes"><img src="docs/images/cookbook/expression-dunes.png" width="200" alt="Dunas (vincos com abs)"><br><sub>Dunas (vincos com abs)</sub></a></td></tr>
</table>

<!-- cookbook:end -->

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
