[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Textos

Título, anotações em coordenadas de tela, rótulos presos a pontos 3D e textos deitados em planos.

Receitas desta página:

- [Título e anotações nos cantos](#text-annotations)
- [Rótulos em pontos 3D](#text-point-labels)
- [Texto em planos 3D](#text-plane-text)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="text-annotations"></a>

## Título e anotações nos cantos

plot.Title e plot.Add.Annotation: posição em pixels, alinhada a um canto ou borda.

<img src="../images/cookbook/text-annotations.png" alt="Título e anotações nos cantos">

<sub>[PNG](../images/cookbook/text-annotations.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `TextRecipes.Annotations`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Title("Título do gráfico");
plot.Add.Annotation("Canto superior esquerdo", Alignment.UpperLeft);
var note = plot.Add.Annotation("max = 8.1 em (0, 1.6)", Alignment.LowerRight);
note.FontColor = Colors.Red;
```

<a id="text-point-labels"></a>

## Rótulos em pontos 3D

plot.Add.Text: o texto segue o ponto na tela, com marcador opcional.

<img src="../images/cookbook/text-point-labels.png" alt="Rótulos em pontos 3D">

<sub>[PNG](../images/cookbook/text-point-labels.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `TextRecipes.PointLabels`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Add.Text("Pico", 0, 1.58, 8.1);
plot.Add.Text("Vale", 0.23, -1.63, -6.5);
var saddle = plot.Add.Text("Sela", -0.46, -0.63, 1.0);
saddle.FontColor = new Color(214, 39, 40);
```

<a id="text-plane-text"></a>

## Texto em planos 3D

plot.Add.PlaneText: o texto é desenhado no plano dado (direções right e up) e gira com a cena.

<img src="../images/cookbook/text-plane-text.png" alt="Texto em planos 3D">

<sub>[PNG](../images/cookbook/text-plane-text.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `TextRecipes.PlaneText`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Add.PlaneText("Plano XY (z = -7)", new Coordinates3D(-2.8, -2.5, -7), new Vector3d(1, 0, 0), new Vector3d(0, 1, 0), 0.5);
plot.Add.PlaneText("Plano YZ (x = -3)", new Coordinates3D(-3, -2.5, 3), new Vector3d(0, 1, 0), new Vector3d(0, 0, 1), 1.2);
```

---

← [Iluminação](lighting.md) · [Índice do cookbook](README.md) · [Legenda e colorbar](legend-colorbar.md) →
