[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Legenda e colorbar

Legenda com os plottables que têm LegendText; colorbar estilo MATLAB para qualquer IHasColorAxis.

Receitas desta página:

- [Legenda](#legend-colorbar-legend)
- [Colorbar com título](#legend-colorbar-colorbar)
- [Colorbar de uma linha](#legend-colorbar-colorbar-for-line)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="legend-colorbar-legend"></a>

## Legenda

Legend.IsVisible e Legend.Alignment; os itens vêm de LegendText.

<img src="../images/cookbook/legend-colorbar-legend.png" alt="Legenda">

<sub>[PNG](../images/cookbook/legend-colorbar-legend.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `LegendAndColorbar.Legend`</sub>

```cs
var a = plot.Add.Function((x, y) => 0.1 * (x * x + y * y), -3, 3, -3, 3, 25, 25);
a.SolidColor = new Color(31, 119, 180);
a.LegendText = "Paraboloide";
var b = plot.Add.Function((x, y) => 2 + 0.5 * Math.Sin(2 * x), -3, 3, -3, 3, 25, 25);
b.SolidColor = new Color(255, 127, 14);
b.Opacity = 0.6f;
b.LegendText = "Onda (60%)";
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
```

<a id="legend-colorbar-colorbar"></a>

## Colorbar com título

plot.Add.Colorbar(fonte, título): mesma altura da área do gráfico; reserva espaço à direita.

<img src="../images/cookbook/legend-colorbar-colorbar.png" alt="Colorbar com título">

<sub>[PNG](../images/cookbook/legend-colorbar-colorbar.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `LegendAndColorbar.Colorbar`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
surface.Colormap = new Jet();
plot.Add.Colorbar(surface, "Pressão [kPa]");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
```

<a id="legend-colorbar-colorbar-for-line"></a>

## Colorbar de uma linha

Scatter3D com colormap também é fonte de colorbar.

<img src="../images/cookbook/legend-colorbar-colorbar-for-line.png" alt="Colorbar de uma linha">

<sub>[PNG](../images/cookbook/legend-colorbar-colorbar-for-line.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `LegendAndColorbar.ColorbarForLine`</sub>

```cs
double[] xs, ys, zs;
SampleData.Lorenz(6000, 0.005, out xs, out ys, out zs);
var line = plot.Add.ScatterLine(xs, ys, zs);
line.Colormap = new Jet();
plot.Add.Colorbar(line, "z");
```

---

← [Textos](text.md) · [Índice do cookbook](README.md) · [Plottables customizados](custom.md) →
