[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Superfícies z = f(x, y)

Surface3D: grade regular em X e Y, com colormap ou cor sólida, arestas, marcadores, transparência e buracos.

Receitas desta página:

- [Colormap](#surfaces-colormap)
- [Jet com arestas](#surfaces-jet-with-edges)
- [Cor sólida](#surfaces-solid-color)
- [Grade explícita](#surfaces-explicit-grid)
- [Marcadores nos nós](#surfaces-markers)
- [Transparência](#surfaces-transparency)
- [Faixa fixa do colormap](#surfaces-colormap-range)
- [Buracos com NaN](#surfaces-holes)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="surfaces-colormap"></a>

## Colormap

A cor de cada nó vem da altura, pelo colormap (Viridis por padrão).

<img src="../images/cookbook/surfaces-colormap.png" alt="Colormap">

<sub>[PNG](../images/cookbook/surfaces-colormap.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Colormap`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
surface.Colormap = new Viridis();
plot.Add.Colorbar(surface);
```

<a id="surfaces-jet-with-edges"></a>

## Jet com arestas

ShowEdges desenha as arestas dos quadriláteros; a largura é em pixels.

<img src="../images/cookbook/surfaces-jet-with-edges.png" alt="Jet com arestas">

<sub>[PNG](../images/cookbook/surfaces-jet-with-edges.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.JetWithEdges`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 30, 30);
surface.Colormap = new Jet();
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 120);
```

<a id="surfaces-solid-color"></a>

## Cor sólida

SolidColor ignora o colormap; a iluminação dá o relevo.

<img src="../images/cookbook/surfaces-solid-color.png" alt="Cor sólida">

<sub>[PNG](../images/cookbook/surfaces-solid-color.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.SolidColor`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
surface.SolidColor = new Color(0, 114, 189);
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 30, 70, 110);
```

<a id="surfaces-explicit-grid"></a>

## Grade explícita

plot.Add.Surface recebe os vetores X e Y e a matriz Z[i, j] (espaçamento não uniforme é permitido).

<img src="../images/cookbook/surfaces-explicit-grid.png" alt="Grade explícita">

<sub>[PNG](../images/cookbook/surfaces-explicit-grid.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.ExplicitGrid`</sub>

```cs
double[] xs = { 0, 0.1, 0.3, 0.6, 1.0, 1.5, 2.1, 2.8, 3.6, 4.5 };
double[] ys = { 0, 0.5, 1, 1.5, 2, 2.5, 3 };
var zs = new double[xs.Length, ys.Length];
for (int i = 0; i < xs.Length; i++)
    for (int j = 0; j < ys.Length; j++)
        zs[i, j] = Math.Exp(-xs[i] / 2) * Math.Cos(2 * ys[j]);

var surface = plot.Add.Surface(xs, ys, zs);
surface.ShowEdges = true;
plot.Axes.SetLabels("x (não uniforme)", "y", "z");
```

<a id="surfaces-markers"></a>

## Marcadores nos nós

Marcadores em pixels de tela, a cada MarkerEvery nós, com a cor do colormap.

<img src="../images/cookbook/surfaces-markers.png" alt="Marcadores nos nós">

<sub>[PNG](../images/cookbook/surfaces-markers.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Markers`</sub>

```cs
var surface = plot.Add.Function(SampleData.Sinc, -8, 8, -8, 8, 41, 41);
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 60);
surface.ShowMarkers(MarkerShape.FilledCircle, 5);
surface.MarkerEvery = 2;
```

<a id="surfaces-transparency"></a>

## Transparência

Opacity < 1: os triângulos são ordenados de trás para frente a cada quadro.

<img src="../images/cookbook/surfaces-transparency.png" alt="Transparência">

<sub>[PNG](../images/cookbook/surfaces-transparency.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Transparency`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
surface.Opacity = 0.55f;
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 90);
```

<a id="surfaces-colormap-range"></a>

## Faixa fixa do colormap

ColormapRange fixa os valores das cores extremas (útil para comparar figuras).

<img src="../images/cookbook/surfaces-colormap-range.png" alt="Faixa fixa do colormap">

<sub>[PNG](../images/cookbook/surfaces-colormap-range.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.ColormapRange`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
surface.Colormap = new Jet();
surface.ColormapRange = new CoordinateRange(-2, 2);
plot.Add.Colorbar(surface, "z (saturado em ±2)");
```

<a id="surfaces-holes"></a>

## Buracos com NaN

Nós com NaN não geram faces: recortes arbitrários na grade.

<img src="../images/cookbook/surfaces-holes.png" alt="Buracos com NaN">

<sub>[PNG](../images/cookbook/surfaces-holes.png) · fonte: [`Surfaces.cs`](../../examples/Plot3D.Examples/Cookbook/Surfaces.cs) → `Surfaces.Holes`</sub>

```cs
var surface = plot.Add.Function((x, y) =>
{
    double r = Math.Sqrt(x * x + y * y);
    return r < 1 || r > 3 ? double.NaN : Math.Cos(2 * r) / r;
}, -3, 3, -3, 3, 61, 61);
surface.Colormap = new Viridis();
```

---

← [Primeiros passos](quickstart.md) · [Índice do cookbook](README.md) · [Superfícies paramétricas](parametric.md) →
