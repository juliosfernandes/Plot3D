[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Pontos e linhas

Scatter3D: marcadores em pixels de tela (formas do ScottPlot), linhas e cores por colormap.

Receitas desta página:

- [Formas de marcador](#scatter-marker-shapes)
- [Linha colorida pelo tempo: atrator de Lorenz](#scatter-lorenz)
- [Duas nuvens com legenda](#scatter-two-clusters)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="scatter-marker-shapes"></a>

## Formas de marcador

Todas as MarkerShape; o tamanho é sempre em pixels, independente do zoom.

<img src="../images/cookbook/scatter-marker-shapes.png" alt="Formas de marcador">

<sub>[PNG](../images/cookbook/scatter-marker-shapes.png) · [SVG](../images/cookbook/scatter-marker-shapes.svg) · fonte: [`TriSurfacesAndScatter.cs`](../../examples/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `Scatter.MarkerShapes`</sub>

```cs
MarkerShape[] shapes = (MarkerShape[])Enum.GetValues(typeof(MarkerShape));
for (int s = 1; s < shapes.Length; s++)
{
    var xs = new double[6];
    var ys = new double[6];
    var zs = new double[6];
    for (int i = 0; i < 6; i++) { xs[i] = i; ys[i] = 0; zs[i] = -s; }
    var row = plot.Add.Scatter(xs, ys, zs);
    row.MarkerShape = shapes[s];
    row.MarkerSize = 12;
    row.LineWidth = 1;
    row.LegendText = shapes[s].ToString();
}
plot.Legend.IsVisible = true;
plot.SetView(ViewPreset.XZ);
```

<a id="scatter-lorenz"></a>

## Linha colorida pelo tempo: atrator de Lorenz

Colormap numa Scatter3D colore os vértices pela ordem (tempo).

<img src="../images/cookbook/scatter-lorenz.png" alt="Linha colorida pelo tempo: atrator de Lorenz">

<sub>[PNG](../images/cookbook/scatter-lorenz.png) · fonte: [`TriSurfacesAndScatter.cs`](../../examples/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `Scatter.Lorenz`</sub>

```cs
double[] xs, ys, zs;
SampleData.Lorenz(8000, 0.005, out xs, out ys, out zs);
var line = plot.Add.ScatterLine(xs, ys, zs);
line.Colormap = new Viridis();
line.LineWidth = 1.2f;
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x", "y", "z");
plot.Title("Atrator de Lorenz (RK4, dt = 0.005)");
plot.Camera.Azimuth = -45;
plot.Camera.Elevation = 20;
```

<a id="scatter-two-clusters"></a>

## Duas nuvens com legenda

Uma cor por série (paleta Category10), marcadores abertos e fechados.

<img src="../images/cookbook/scatter-two-clusters.png" alt="Duas nuvens com legenda">

<sub>[PNG](../images/cookbook/scatter-two-clusters.png) · [SVG](../images/cookbook/scatter-two-clusters.svg) · fonte: [`TriSurfacesAndScatter.cs`](../../examples/Plot3D.Examples/Cookbook/TriSurfacesAndScatter.cs) → `Scatter.TwoClusters`</sub>

```cs
var random = new Random(3);
var a = plot.Add.ScatterPoints(SampleData.RandomNormal(random, 150, 0, 0.6), SampleData.RandomNormal(random, 150, 0, 0.6), SampleData.RandomNormal(random, 150, 0, 0.6));
a.MarkerShape = MarkerShape.FilledCircle;
a.MarkerSize = 6;
a.LegendText = "Classe A";
var b = plot.Add.ScatterPoints(SampleData.RandomNormal(random, 150, 2, 0.5), SampleData.RandomNormal(random, 150, 1.5, 0.5), SampleData.RandomNormal(random, 150, 1, 0.5));
b.MarkerShape = MarkerShape.OpenTriangleUp;
b.MarkerSize = 8;
b.LegendText = "Classe B";
plot.Legend.IsVisible = true;
```

---

← [Malhas de triângulos](trisurface.md) · [Índice do cookbook](README.md) · [Eixos, ticks e grades](axes.md) →
