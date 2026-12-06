[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Primeiros passos

Os plots mais simples: uma superfície, uma linha, uma nuvem de pontos e várias coisas juntas.

Receitas desta página:

- [Superfície a partir de uma função](#quickstart-surface-from-function)
- [Linha 3D](#quickstart-line)
- [Nuvem de pontos](#quickstart-point-cloud)
- [Vários plottables, rótulos e legenda](#quickstart-combined)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="quickstart-surface-from-function"></a>

## Superfície a partir de uma função

plot.Add.Function amostra z = f(x, y) numa grade regular e colore pela altura.

<img src="../images/cookbook/quickstart-surface-from-function.png" alt="Superfície a partir de uma função">

<sub>[PNG](../images/cookbook/quickstart-surface-from-function.png) · fonte: [`Quickstart.cs`](../../examples/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.SurfaceFromFunction`</sub>

```cs
plot.Add.Function(SampleData.Sinc, -10, 10, -10, 10, 60, 60);
```

<a id="quickstart-line"></a>

## Linha 3D

plot.Add.ScatterLine liga os pontos na ordem dada.

<img src="../images/cookbook/quickstart-line.png" alt="Linha 3D">

<sub>[PNG](../images/cookbook/quickstart-line.png) · [SVG](../images/cookbook/quickstart-line.svg) · fonte: [`Quickstart.cs`](../../examples/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.Line`</sub>

```cs
int n = 400;
var xs = new double[n];
var ys = new double[n];
var zs = new double[n];
for (int i = 0; i < n; i++)
{
    double t = i * 6 * Math.PI / (n - 1);
    xs[i] = Math.Cos(t);
    ys[i] = Math.Sin(t);
    zs[i] = t / (2 * Math.PI);
}
var helix = plot.Add.ScatterLine(xs, ys, zs);
helix.LineWidth = 2;
```

<a id="quickstart-point-cloud"></a>

## Nuvem de pontos

plot.Add.ScatterPoints desenha só marcadores; o tamanho é em pixels de tela.

<img src="../images/cookbook/quickstart-point-cloud.png" alt="Nuvem de pontos">

<sub>[PNG](../images/cookbook/quickstart-point-cloud.png) · [SVG](../images/cookbook/quickstart-point-cloud.svg) · fonte: [`Quickstart.cs`](../../examples/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.PointCloud`</sub>

```cs
var random = new Random(0);
double[] xs = SampleData.RandomNormal(random, 500);
double[] ys = SampleData.RandomNormal(random, 500);
double[] zs = SampleData.RandomNormal(random, 500);
var cloud = plot.Add.ScatterPoints(xs, ys, zs);
cloud.MarkerSize = 5;
```

<a id="quickstart-combined"></a>

## Vários plottables, rótulos e legenda

Cada plot.Add.* cria um plottable; a legenda lista os que têm LegendText.

<img src="../images/cookbook/quickstart-combined.png" alt="Vários plottables, rótulos e legenda">

<sub>[PNG](../images/cookbook/quickstart-combined.png) · fonte: [`Quickstart.cs`](../../examples/Plot3D.Examples/Cookbook/Quickstart.cs) → `Quickstart.Combined`</sub>

```cs
var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3, 40, 40);
surface.Colormap = new Viridis();
surface.LegendText = "sin(x)·cos(y)";

var xs = new double[100];
var ys = new double[100];
var zs = new double[100];
for (int i = 0; i < 100; i++)
{
    xs[i] = -3 + 6.0 * i / 99;
    ys[i] = 0;
    zs[i] = Math.Sin(xs[i]) + 0.05;
}
var cut = plot.Add.ScatterLine(xs, ys, zs, Colors.Red);
cut.LineWidth = 3;
cut.LegendText = "Corte y = 0";

plot.Axes.SetLabels("x", "y", "z");
plot.Title("Superfície e corte");
plot.Legend.IsVisible = true;
```

---

[Índice do cookbook](README.md) · [Superfícies z = f(x, y)](surfaces.md) →
