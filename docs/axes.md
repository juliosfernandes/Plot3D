[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · **Eixos** · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Eixos, ticks, grades, legenda e colorbar

Os eixos são estado em `plot.Axes` (`AxisManager3D`), não plottables. `XAxis`, `YAxis` e `ZAxis` (`IAxis3D`)
guardam faixa, rótulo, gerador de ticks e estilo; `DefaultGrid` (`DefaultGrid3D`) desenha painéis, grades e box.

## Estilos prontos

```csharp
plot.Axes.ApplyStyle(AxesStyle.Matlab);       // ticks para fora, box nos planos de trás, sem painéis
plot.Axes.ApplyStyle(AxesStyle.Matplotlib);   // painéis cinza nos planos de trás (mplot3d)
```

<table><tr>
<td><img src="images/cookbook/axes-matlab-style.png" width="380"><br><sub>MATLAB</sub></td>
<td><img src="images/cookbook/axes-matplotlib-style.png" width="380"><br><sub>matplotlib</sub></td>
</tr></table>

## Ticks

As opções seguem as propriedades do MATLAB (`TickDir`, `TickLength`, `XMinorTick`):

| Propriedade (`IAxis3D`) | Padrão | Efeito |
|---|---|---|
| `TickDirection` | `Out` | `In`, `Out`, `Both` ou `None` |
| `TickLength` | 0.025 | fração do maior eixo na tela (como o MATLAB) |
| `ShowMinorTicks` | `false` | ticks menores (4 ou 5 divisões, automático) |
| `MinorTickLengthRatio` | 0.5 | comprimento dos menores em relação aos maiores |
| `TickLabelPadding` | 4 px | distância entre a ponta do tick e o número |
| `LabelPadding` | 8 px | distância entre os números e o título do eixo |
| `TickGenerator` | `NumericAutomatic` | troque para posições/rótulos próprios |

Como no MATLAB, os ticks saem da aresta do eixo na direção do eixo vizinho mais horizontal na tela, os números
ficam além das pontas dos ticks, alinhados por essa direção, e o título fica além dos números (o de Z, girado).

<table><tr>
<td><img src="images/cookbook/axes-minor-ticks-and-grid.png" width="250"><br><sub>ticks e grade menores</sub></td>
<td><img src="images/cookbook/axes-ticks-in-dashed-grid.png" width="250"><br><sub>ticks para dentro, grade tracejada</sub></td>
<td><img src="images/cookbook/axes-full-box.png" width="250"><br><sub>ticks nos dois lados, box completo</sub></td>
</tr></table>

## Grades e box

| Propriedade (`DefaultGrid3D`) | Efeito |
|---|---|
| `XMajor`, `YMajor`, `ZMajor` | grade maior por eixo (MATLAB `XGrid`) |
| `XMinor`, `YMinor`, `ZMinor` / `SetMinor(bool)` | grade menor por eixo (MATLAB `XMinorGrid`) |
| `MajorLineStyle`, `MinorLineStyle` | cor, largura e `Pattern` (`Solid`, `Dashed`, `Dotted`, `DashDot`) |
| `BoxStyle` | `None`, `Back` (arestas dos planos de trás) ou `Full` |
| `ShowPanes`, `PaneFillColor` | painéis de fundo (matplotlib) |

<img src="images/cookbook/axes-selective-grid.png" width="380">

## Limites e autoscale

```csharp
plot.Axes.SetLimits(xMin, xMax, yMin, yMax, zMin, zMax);
plot.Axes.SetLimitsZ(-10, 10);   // o autoscale não muda mais o Z
plot.Axes.AutoScale();           // ajusta aos dados (com margem fracionária)
plot.AutoZoom();                 // reenquadra a câmera na caixa
```

Adicionar plottables sem limites de dados (colorbar, anotações) não apaga limites definidos por você.

## Proporções: preencher a janela, caixa cúbica, escala igual

| Opção | Efeito |
|---|---|
| `FillMode = StretchToFill` (padrão) | a caixa projetada é esticada para ocupar a área do gráfico, como no MATLAB |
| `FillMode = Cube` | a caixa mantém as proporções (`BoxAspect`); o enquadramento não muda ao girar |
| `EqualScale = true` | uma unidade de dado tem o mesmo comprimento em X, Y e Z (MATLAB `axis equal`); funciona nos dois modos |
| `PlotAreaPadding` | margens (pixels) em volta da área do gráfico |
| `Frameless()` | esconde eixos e grades e reduz as margens |

<table><tr>
<td><img src="images/cookbook/camera-cube-box.png" width="250"><br><sub>Cube</sub></td>
<td><img src="images/cookbook/axes-equal-scale.png" width="250"><br><sub>EqualScale</sub></td>
<td><img src="images/cookbook/axes-frameless.png" width="250"><br><sub>Frameless</sub></td>
</tr></table>

## Legenda

```csharp
surface.LegendText = "Medição";
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
```

Os itens vêm de `LegendItems` de cada plottable (`LegendText` nos prontos).

## Colorbar

```csharp
var surface = plot.Add.Function(f, -3, 3, -3, 3);
var colorbar = plot.Add.Colorbar(surface, "Pressão [kPa]");
colorbar.BarWidth = 16;
```

A colorbar usa o colormap e a faixa de cor da fonte (`IHasColorAxis`), fica com a altura da área do gráfico e
reserva espaço à direita.

<table><tr>
<td><img src="images/cookbook/legend-colorbar-legend.png" width="380"></td>
<td><img src="images/cookbook/legend-colorbar-colorbar.png" width="380"></td>
</tr></table>

Mais exemplos: [cookbook de eixos](cookbook/axes.md), [legenda e colorbar](cookbook/legend-colorbar.md),
[câmera e vistas](cookbook/camera.md).
