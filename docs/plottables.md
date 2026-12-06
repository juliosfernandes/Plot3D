[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · **Plottables** · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Plottables

Todo plottable implementa `IPlottable3D` (`IsVisible`, `Axes`, `LegendItems`, `GetAxisLimits()`, `Render(rp)`).
Os prontos herdam de `Plottable3DBase` e implementam as interfaces de capacidade conforme o caso:

| Plottable | Criado com | `IHitTestable` | `ISelectable` | `IHasColorAxis` | `IOccluder` | `ITransparent` |
|---|---|:-:|:-:|:-:|:-:|:-:|
| `Surface3D` | `Add.Function`, `Add.Surface` | vértices | ✓ | ✓ | opaca | `Opacity` |
| `ParametricSurface3D` | `Add.ParametricSurface`, `Add.Sphere` | faces (quad mais próximo) | ✓ | ✓ | opaca | `Opacity` |
| `TriSurface3D` | `Add.TriSurface` | vértices | ✓ | ✓ | opaca | `Opacity` |
| `Scatter3D` | `Add.Scatter`, `ScatterLine`, `ScatterPoints` | pontos | ✓ | ✓ (com colormap) | | alfa das cores |
| `Colorbar` | `Add.Colorbar` | | | | | |
| `Annotation` | `Add.Annotation`, `plot.Title` | | | | | |
| `Text3D` | `Add.Text` | | | | | |
| `PlaneText3D` | `Add.PlaneText` | | | | | |

## Surface3D — z = f(x, y)

Grade regular em X e Y (espaçamento pode ser não uniforme). NaN deixa buracos.

| Propriedade | Efeito |
|---|---|
| `Colormap`, `ColormapRange` | cor pela altura; faixa fixa opcional |
| `SolidColor` | cor única (ignora o colormap) |
| `Opacity` | < 1 ativa a ordenação de transparência |
| `Ambient`, `IsLit` | luz ambiente (0–1) e iluminação ligada/desligada (ver [Iluminação](lighting.md)) |
| `ShowEdges`, `EdgeLineStyle` | arestas dos quadriláteros (largura em pixels) |
| `ShowMarkers(shape, size)`, `MarkerEvery`, `MarkersUseColormap` | marcadores nos nós (tamanho em pixels) |
| `LegendText`, `IsHighlightEnabled`, `HighlightTarget`, `HighlightColor` | legenda e hover |

<table><tr>
<td><img src="images/cookbook/surfaces-colormap.png" width="250"></td>
<td><img src="images/cookbook/surfaces-markers.png" width="250"></td>
<td><img src="images/cookbook/surfaces-holes.png" width="250"></td>
</tr></table>

Receitas: [Superfícies](cookbook/surfaces.md).

## ParametricSurface3D — (u, v) → (x, y, z)

Superfícies que dobram ou fecham (esferas, toros, revolução, tubos). Além das propriedades da `Surface3D`:

| Propriedade | Efeito |
|---|---|
| `ColorValues` | escalar por nó (pressão, temperatura...) mapeado pelo colormap; `null` = colorir por Z |
| `HitTestAllFaces(pixel)` | todos os quads sob o pixel, do mais próximo ao mais distante |
| `QuadHitInfo` (no `HitTestResult.Tag`) | índices (i, j), triângulo e pesos baricêntricos do ponto atingido |

<table><tr>
<td><img src="images/cookbook/parametric-torus.png" width="250"></td>
<td><img src="images/cookbook/parametric-color-values.png" width="250"></td>
<td><img src="images/cookbook/parametric-teacup.png" width="250"></td>
</tr></table>

Receitas: [Superfícies paramétricas](cookbook/parametric.md).

## TriSurface3D — malha de triângulos

Sem índices, os pontos (x, y) são triangulados por Delaunay; com índices (3 por triângulo), qualquer malha.
`VertexColors` permite uma cor por vértice (interpolada suavemente em todos os backends).

<table><tr>
<td><img src="images/cookbook/trisurface-scattered-measurements.png" width="250"></td>
<td><img src="images/cookbook/trisurface-explicit-triangles.png" width="250"></td>
</tr></table>

Receitas: [Malhas de triângulos](cookbook/trisurface.md).

## Scatter3D — pontos e linhas

| Propriedade | Efeito |
|---|---|
| `LineStyle`, `LineWidth`, `LineColor` | linha ligando os pontos (largura em pixels) |
| `MarkerStyle`, `MarkerShape`, `MarkerSize`, `MarkerColor` | marcadores (formas do ScottPlot, tamanho em pixels) |
| `Colormap` | cor por vértice ao longo da série (e fonte de colorbar) |

<table><tr>
<td><img src="images/cookbook/scatter-marker-shapes.png" width="250"></td>
<td><img src="images/cookbook/scatter-lorenz.png" width="250"></td>
<td><img src="images/cookbook/scatter-two-clusters.png" width="250"></td>
</tr></table>

Receitas: [Pontos e linhas](cookbook/scatter.md).

## Colorbar

`plot.Add.Colorbar(fonte, "título")` para qualquer `IHasColorAxis` (superfícies, scatters com colormap ou um
plottable seu). Fica à direita, com a altura da área do gráfico, e reserva espaço (`IReservesPlotArea`), então
a caixa dos eixos encolhe. Propriedades: `Label`, `TickLabelStyle`, `BarWidth`, `Gap`, `TickLength`,
`TickGenerator`, `Resolution`.

## Textos

| Tipo | Coordenadas | Uso |
|---|---|---|
| `Annotation` / `plot.Title` | pixels, alinhado a um canto ou borda | títulos, notas |
| `Text3D` | ponto 3D (segue o ponto na tela, tamanho em pixels) | rótulos de pontos |
| `PlaneText3D` | plano 3D (direções `Right`, `Up`, altura em unidades de dados) | textos "pintados" na cena |

<table><tr>
<td><img src="images/cookbook/text-annotations.png" width="250"></td>
<td><img src="images/cookbook/text-point-labels.png" width="250"></td>
<td><img src="images/cookbook/text-plane-text.png" width="250"></td>
</tr></table>

## Seus próprios plottables

Veja [Plottables customizados](custom-plottables.md): herdando de `Plottable3DBase`, um plottable novo tem
cache de geometria, hit test, seleção, hover e exportação para todos os backends com poucas linhas.
