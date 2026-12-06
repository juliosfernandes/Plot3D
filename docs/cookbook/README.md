[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **Cookbook** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Cookbook

67 receitas em 13 categorias. Cada figura foi gerada pelo próprio código mostrado na página (os testes de render executam todas as receitas a cada commit; `tools/make_docs.py` monta as páginas).

- [Primeiros passos](quickstart.md) — Os plots mais simples: uma superfície, uma linha, uma nuvem de pontos e várias coisas juntas.
- [Superfícies z = f(x, y)](surfaces.md) — Surface3D: grade regular em X e Y, com colormap ou cor sólida, arestas, marcadores, transparência e buracos.
- [Superfícies paramétricas](parametric.md) — ParametricSurface3D: grade (u, v) → (x, y, z), que pode dobrar e fechar. Esferas, toros, superfícies de revolução e objetos do mundo real.
- [Malhas de triângulos](trisurface.md) — TriSurface3D: pontos irregulares triangulados por Delaunay, ou triângulos explícitos.
- [Pontos e linhas](scatter.md) — Scatter3D: marcadores em pixels de tela (formas do ScottPlot), linhas e cores por colormap.
- [Eixos, ticks e grades](axes.md) — Estilos MATLAB e matplotlib, direção e comprimento dos ticks, ticks menores, grades maior e menor, box, limites, escala igual e eixos ocultos.
- [Câmera e vistas](camera.md) — Vistas predefinidas, octantes, projeção ortográfica (padrão) ou perspectiva, preencher a janela ou caixa cúbica.
- [Iluminação](lighting.md) — Uma luz direcional (plot.Lighting) presa à câmera ou fixa na cena, luz ambiente por superfície e superfícies sem iluminação.
- [Textos](text.md) — Título, anotações em coordenadas de tela, rótulos presos a pontos 3D e textos deitados em planos.
- [Legenda e colorbar](legend-colorbar.md) — Legenda com os plottables que têm LegendText; colorbar estilo MATLAB para qualquer IHasColorAxis.
- [Plottables customizados](custom.md) — Como criar um plottable novo herdando de Plottable3DBase. O código completo do Quiver3D está em examples/Plot3D.Examples/Quiver3D.cs.
- [CFD e geometria](cfd.md) — Geometrias com escala preservada (EqualScale + Cube), sem eixos, coloridas por um campo escalar.
- [Funções digitadas](expression.md) — ExpressionSurface3D: z = f(x, y) escrita como texto ('sinc(sqrt(x^2 + y^2))') e compilada pelo AlgebraicParser; expressão, domínio e resolução continuam editáveis.

## [Primeiros passos](quickstart.md)

<table>
<tr><td align="center" valign="top"><a href="quickstart.md#quickstart-surface-from-function"><img src="../images/cookbook/quickstart-surface-from-function.png" width="250" alt="Superfície a partir de uma função"><br><sub>Superfície a partir de uma função</sub></a></td><td align="center" valign="top"><a href="quickstart.md#quickstart-line"><img src="../images/cookbook/quickstart-line.png" width="250" alt="Linha 3D"><br><sub>Linha 3D</sub></a></td><td align="center" valign="top"><a href="quickstart.md#quickstart-point-cloud"><img src="../images/cookbook/quickstart-point-cloud.png" width="250" alt="Nuvem de pontos"><br><sub>Nuvem de pontos</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="quickstart.md#quickstart-combined"><img src="../images/cookbook/quickstart-combined.png" width="250" alt="Vários plottables, rótulos e legenda"><br><sub>Vários plottables, rótulos e legenda</sub></a></td></tr>
</table>

## [Superfícies z = f(x, y)](surfaces.md)

<table>
<tr><td align="center" valign="top"><a href="surfaces.md#surfaces-colormap"><img src="../images/cookbook/surfaces-colormap.png" width="250" alt="Colormap"><br><sub>Colormap</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-jet-with-edges"><img src="../images/cookbook/surfaces-jet-with-edges.png" width="250" alt="Jet com arestas"><br><sub>Jet com arestas</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-solid-color"><img src="../images/cookbook/surfaces-solid-color.png" width="250" alt="Cor sólida"><br><sub>Cor sólida</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="surfaces.md#surfaces-explicit-grid"><img src="../images/cookbook/surfaces-explicit-grid.png" width="250" alt="Grade explícita"><br><sub>Grade explícita</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-markers"><img src="../images/cookbook/surfaces-markers.png" width="250" alt="Marcadores nos nós"><br><sub>Marcadores nos nós</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-transparency"><img src="../images/cookbook/surfaces-transparency.png" width="250" alt="Transparência"><br><sub>Transparência</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="surfaces.md#surfaces-colormap-range"><img src="../images/cookbook/surfaces-colormap-range.png" width="250" alt="Faixa fixa do colormap"><br><sub>Faixa fixa do colormap</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-holes"><img src="../images/cookbook/surfaces-holes.png" width="250" alt="Buracos com NaN"><br><sub>Buracos com NaN</sub></a></td></tr>
</table>

## [Superfícies paramétricas](parametric.md)

<table>
<tr><td align="center" valign="top"><a href="parametric.md#parametric-sphere"><img src="../images/cookbook/parametric-sphere.png" width="250" alt="Esfera"><br><sub>Esfera</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-torus"><img src="../images/cookbook/parametric-torus.png" width="250" alt="Toro"><br><sub>Toro</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-mobius"><img src="../images/cookbook/parametric-mobius.png" width="250" alt="Faixa de Möbius"><br><sub>Faixa de Möbius</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="parametric.md#parametric-color-values"><img src="../images/cookbook/parametric-color-values.png" width="250" alt="Cor por um escalar"><br><sub>Cor por um escalar</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-teapot"><img src="../images/cookbook/parametric-teapot.png" width="250" alt="Bule de Utah"><br><sub>Bule de Utah</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-vase"><img src="../images/cookbook/parametric-vase.png" width="250" alt="Vaso (superfície de revolução com Shapes.Revolve)"><br><sub>Vaso (superfície de revolução com Shapes.Revolve)</sub></a></td></tr>
</table>

## [Malhas de triângulos](trisurface.md)

<table>
<tr><td align="center" valign="top"><a href="trisurface.md#trisurface-scattered-measurements"><img src="../images/cookbook/trisurface-scattered-measurements.png" width="250" alt="Medições dispersas + Delaunay"><br><sub>Medições dispersas + Delaunay</sub></a></td><td align="center" valign="top"><a href="trisurface.md#trisurface-explicit-triangles"><img src="../images/cookbook/trisurface-explicit-triangles.png" width="250" alt="Triângulos explícitos"><br><sub>Triângulos explícitos</sub></a></td></tr>
</table>

## [Pontos e linhas](scatter.md)

<table>
<tr><td align="center" valign="top"><a href="scatter.md#scatter-marker-shapes"><img src="../images/cookbook/scatter-marker-shapes.png" width="250" alt="Formas de marcador"><br><sub>Formas de marcador</sub></a></td><td align="center" valign="top"><a href="scatter.md#scatter-lorenz"><img src="../images/cookbook/scatter-lorenz.png" width="250" alt="Linha colorida pelo tempo: atrator de Lorenz"><br><sub>Linha colorida pelo tempo: atrator de Lorenz</sub></a></td><td align="center" valign="top"><a href="scatter.md#scatter-two-clusters"><img src="../images/cookbook/scatter-two-clusters.png" width="250" alt="Duas nuvens com legenda"><br><sub>Duas nuvens com legenda</sub></a></td></tr>
</table>

## [Eixos, ticks e grades](axes.md)

<table>
<tr><td align="center" valign="top"><a href="axes.md#axes-matlab-style"><img src="../images/cookbook/axes-matlab-style.png" width="250" alt="Estilo MATLAB"><br><sub>Estilo MATLAB</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-matplotlib-style"><img src="../images/cookbook/axes-matplotlib-style.png" width="250" alt="Estilo matplotlib"><br><sub>Estilo matplotlib</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-minor-ticks-and-grid"><img src="../images/cookbook/axes-minor-ticks-and-grid.png" width="250" alt="Ticks menores e grade menor"><br><sub>Ticks menores e grade menor</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="axes.md#axes-ticks-in-dashed-grid"><img src="../images/cookbook/axes-ticks-in-dashed-grid.png" width="250" alt="Ticks para dentro, longos, grade tracejada"><br><sub>Ticks para dentro, longos, grade tracejada</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-full-box"><img src="../images/cookbook/axes-full-box.png" width="250" alt="Box completo, ticks nos dois lados"><br><sub>Box completo, ticks nos dois lados</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-selective-grid"><img src="../images/cookbook/axes-selective-grid.png" width="250" alt="Grade só em alguns eixos"><br><sub>Grade só em alguns eixos</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="axes.md#axes-limits-and-labels"><img src="../images/cookbook/axes-limits-and-labels.png" width="250" alt="Limites e rótulos"><br><sub>Limites e rótulos</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-equal-scale"><img src="../images/cookbook/axes-equal-scale.png" width="250" alt="Escala igual"><br><sub>Escala igual</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-frameless"><img src="../images/cookbook/axes-frameless.png" width="250" alt="Sem eixos"><br><sub>Sem eixos</sub></a></td></tr>
</table>

## [Câmera e vistas](camera.md)

<table>
<tr><td align="center" valign="top"><a href="camera.md#camera-top-view"><img src="../images/cookbook/camera-top-view.png" width="250" alt="Vista de cima (XY)"><br><sub>Vista de cima (XY)</sub></a></td><td align="center" valign="top"><a href="camera.md#camera-side-view"><img src="../images/cookbook/camera-side-view.png" width="250" alt="Vista lateral (XZ)"><br><sub>Vista lateral (XZ)</sub></a></td><td align="center" valign="top"><a href="camera.md#camera-from-below"><img src="../images/cookbook/camera-from-below.png" width="250" alt="Octante (azimute e elevação)"><br><sub>Octante (azimute e elevação)</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="camera.md#camera-perspective"><img src="../images/cookbook/camera-perspective.png" width="250" alt="Perspectiva"><br><sub>Perspectiva</sub></a></td><td align="center" valign="top"><a href="camera.md#camera-cube-box"><img src="../images/cookbook/camera-cube-box.png" width="250" alt="Caixa cúbica"><br><sub>Caixa cúbica</sub></a></td></tr>
</table>

## [Iluminação](lighting.md)

<table>
<tr><td align="center" valign="top"><a href="lighting.md#lighting-default"><img src="../images/cookbook/lighting-default.png" width="250" alt="Luz padrão (camlight right)"><br><sub>Luz padrão (camlight right)</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-headlight"><img src="../images/cookbook/lighting-headlight.png" width="250" alt="Farol (headlight)"><br><sub>Farol (headlight)</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-grazing"><img src="../images/cookbook/lighting-grazing.png" width="250" alt="Luz rasante"><br><sub>Luz rasante</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="lighting.md#lighting-fixed-in-scene"><img src="../images/cookbook/lighting-fixed-in-scene.png" width="250" alt="Luz fixa na cena"><br><sub>Luz fixa na cena</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-ambient"><img src="../images/cookbook/lighting-ambient.png" width="250" alt="Luz ambiente"><br><sub>Luz ambiente</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-unlit"><img src="../images/cookbook/lighting-unlit.png" width="250" alt="Sem iluminação"><br><sub>Sem iluminação</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="lighting.md#lighting-colormap-lit-vs-unlit"><img src="../images/cookbook/lighting-colormap-lit-vs-unlit.png" width="250" alt="Colormap com e sem luz"><br><sub>Colormap com e sem luz</sub></a></td></tr>
</table>

## [Textos](text.md)

<table>
<tr><td align="center" valign="top"><a href="text.md#text-annotations"><img src="../images/cookbook/text-annotations.png" width="250" alt="Título e anotações nos cantos"><br><sub>Título e anotações nos cantos</sub></a></td><td align="center" valign="top"><a href="text.md#text-point-labels"><img src="../images/cookbook/text-point-labels.png" width="250" alt="Rótulos em pontos 3D"><br><sub>Rótulos em pontos 3D</sub></a></td><td align="center" valign="top"><a href="text.md#text-plane-text"><img src="../images/cookbook/text-plane-text.png" width="250" alt="Texto em planos 3D"><br><sub>Texto em planos 3D</sub></a></td></tr>
</table>

## [Legenda e colorbar](legend-colorbar.md)

<table>
<tr><td align="center" valign="top"><a href="legend-colorbar.md#legend-colorbar-legend"><img src="../images/cookbook/legend-colorbar-legend.png" width="250" alt="Legenda"><br><sub>Legenda</sub></a></td><td align="center" valign="top"><a href="legend-colorbar.md#legend-colorbar-colorbar"><img src="../images/cookbook/legend-colorbar-colorbar.png" width="250" alt="Colorbar com título"><br><sub>Colorbar com título</sub></a></td><td align="center" valign="top"><a href="legend-colorbar.md#legend-colorbar-colorbar-for-line"><img src="../images/cookbook/legend-colorbar-colorbar-for-line.png" width="250" alt="Colorbar de uma linha"><br><sub>Colorbar de uma linha</sub></a></td></tr>
</table>

## [Plottables customizados](custom.md)

<table>
<tr><td align="center" valign="top"><a href="custom.md#custom-vortex-quiver"><img src="../images/cookbook/custom-vortex-quiver.png" width="250" alt="Quiver3D: campo de velocidade de um vórtice"><br><sub>Quiver3D: campo de velocidade de um vórtice</sub></a></td><td align="center" valign="top"><a href="custom.md#custom-biot-savart-pixels"><img src="../images/cookbook/custom-biot-savart-pixels.png" width="250" alt="Vórtice de Biot–Savart: setas em pixels"><br><sub>Vórtice de Biot–Savart: setas em pixels</sub></a></td><td align="center" valign="top"><a href="custom.md#custom-biot-savart-data"><img src="../images/cookbook/custom-biot-savart-data.png" width="250" alt="Vórtice de Biot–Savart: setas na escala do modelo"><br><sub>Vórtice de Biot–Savart: setas na escala do modelo</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="custom.md#custom-bubbles"><img src="../images/cookbook/custom-bubbles.png" width="250" alt="Bolhas 5D: x, y, z, cor e tamanho"><br><sub>Bolhas 5D: x, y, z, cor e tamanho</sub></a></td><td align="center" valign="top"><a href="custom.md#custom-biot-savart-pixels-by-magnitude"><img src="../images/cookbook/custom-biot-savart-pixels-by-magnitude.png" width="250" alt="Vórtice de Biot–Savart: pixels proporcionais a |u|"><br><sub>Vórtice de Biot–Savart: pixels proporcionais a |u|</sub></a></td></tr>
</table>

## [CFD e geometria](cfd.md)

<table>
<tr><td align="center" valign="top"><a href="cfd.md#cfd-wing-pressure"><img src="../images/cookbook/cfd-wing-pressure.png" width="250" alt="Asa NACA 0012 com Cp"><br><sub>Asa NACA 0012 com Cp</sub></a></td><td align="center" valign="top"><a href="cfd.md#cfd-panel-body"><img src="../images/cookbook/cfd-panel-body.png" width="250" alt="Corpo com malha de painéis"><br><sub>Corpo com malha de painéis</sub></a></td><td align="center" valign="top"><a href="cfd.md#cfd-transparent-layers"><img src="../images/cookbook/cfd-transparent-layers.png" width="250" alt="Camadas transparentes"><br><sub>Camadas transparentes</sub></a></td></tr>
</table>

## [Funções digitadas](expression.md)

<table>
<tr><td align="center" valign="top"><a href="expression.md#expression-sombrero"><img src="../images/cookbook/expression-sombrero.png" width="250" alt="Sombrero"><br><sub>Sombrero</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-interference"><img src="../images/cookbook/expression-interference.png" width="250" alt="Interferência de duas fontes"><br><sub>Interferência de duas fontes</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-spiral"><img src="../images/cookbook/expression-spiral.png" width="250" alt="Espiral de três braços"><br><sub>Espiral de três braços</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="expression.md#expression-ackley"><img src="../images/cookbook/expression-ackley.png" width="250" alt="Função de Ackley"><br><sub>Função de Ackley</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-rastrigin"><img src="../images/cookbook/expression-rastrigin.png" width="250" alt="Função de Rastrigin"><br><sub>Função de Rastrigin</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-himmelblau"><img src="../images/cookbook/expression-himmelblau.png" width="250" alt="Função de Himmelblau"><br><sub>Função de Himmelblau</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="expression.md#expression-monkey-saddle"><img src="../images/cookbook/expression-monkey-saddle.png" width="250" alt="Sela de macaco"><br><sub>Sela de macaco</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-rose"><img src="../images/cookbook/expression-rose.png" width="250" alt="Rosácea polar"><br><sub>Rosácea polar</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-dunes"><img src="../images/cookbook/expression-dunes.png" width="250" alt="Dunas (vincos com abs)"><br><sub>Dunas (vincos com abs)</sub></a></td></tr>
</table>
