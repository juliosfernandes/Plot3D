[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Eixos, ticks e grades

Estilos MATLAB e matplotlib, direção e comprimento dos ticks, ticks menores, grades maior e menor, box, limites, escala igual e eixos ocultos.

Receitas desta página:

- [Estilo MATLAB](#axes-matlab-style)
- [Estilo matplotlib](#axes-matplotlib-style)
- [Ticks menores e grade menor](#axes-minor-ticks-and-grid)
- [Ticks para dentro, longos, grade tracejada](#axes-ticks-in-dashed-grid)
- [Box completo, ticks nos dois lados](#axes-full-box)
- [Grade só em alguns eixos](#axes-selective-grid)
- [Limites e rótulos](#axes-limits-and-labels)
- [Escala igual](#axes-equal-scale)
- [Sem eixos](#axes-frameless)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="axes-matlab-style"></a>

## Estilo MATLAB

ApplyStyle(Matlab): ticks para fora, box nos planos de trás, grade cinza clara, sem painéis.

<img src="../images/cookbook/axes-matlab-style.png" alt="Estilo MATLAB">

<sub>[PNG](../images/cookbook/axes-matlab-style.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.MatlabStyle`</sub>

```cs
var s = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
s.ShowEdges = true;
s.EdgeLineStyle.Color = new Color(0, 0, 0, 90);
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x", "y", "z");
plot.Add.Colorbar(s);
plot.Title("peaks(49)");
plot.Camera.Azimuth = -37.5f;
plot.Camera.Elevation = 30;
```

<a id="axes-matplotlib-style"></a>

## Estilo matplotlib

ApplyStyle(Matplotlib): painéis cinza nos planos de trás.

<img src="../images/cookbook/axes-matplotlib-style.png" alt="Estilo matplotlib">

<sub>[PNG](../images/cookbook/axes-matplotlib-style.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.MatplotlibStyle`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Axes.ApplyStyle(AxesStyle.Matplotlib);
plot.Axes.SetLabels("x", "y", "z");
```

<a id="axes-minor-ticks-and-grid"></a>

## Ticks menores e grade menor

ShowMinorTicks em cada eixo e grade menor pontilhada (MATLAB: XMinorTick, XMinorGrid).

<img src="../images/cookbook/axes-minor-ticks-and-grid.png" alt="Ticks menores e grade menor">

<sub>[PNG](../images/cookbook/axes-minor-ticks-and-grid.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.MinorTicksAndGrid`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Axes.ApplyStyle(AxesStyle.Matlab);
foreach (IAxis3D axis in new[] { plot.Axes.XAxis, plot.Axes.YAxis, plot.Axes.ZAxis })
    axis.ShowMinorTicks = true;
plot.Axes.DefaultGrid.SetMinor(true);
```

<a id="axes-ticks-in-dashed-grid"></a>

## Ticks para dentro, longos, grade tracejada

TickDirection.In, TickLength (fração do maior eixo na tela) e LinePattern.Dashed.

<img src="../images/cookbook/axes-ticks-in-dashed-grid.png" alt="Ticks para dentro, longos, grade tracejada">

<sub>[PNG](../images/cookbook/axes-ticks-in-dashed-grid.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.TicksInDashedGrid`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Axes.ApplyStyle(AxesStyle.Matlab);
foreach (IAxis3D axis in new[] { plot.Axes.XAxis, plot.Axes.YAxis, plot.Axes.ZAxis })
{
    axis.TickDirection = TickDirection.In;
    axis.TickLength = 0.04f;
}
plot.Axes.DefaultGrid.MajorLineStyle.Pattern = LinePattern.Dashed;
plot.Axes.DefaultGrid.MajorLineStyle.Color = new Color(0, 0, 0, 90);
```

<a id="axes-full-box"></a>

## Box completo, ticks nos dois lados

BoxStyle.Full fecha a caixa; TickDirection.Both.

<img src="../images/cookbook/axes-full-box.png" alt="Box completo, ticks nos dois lados">

<sub>[PNG](../images/cookbook/axes-full-box.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.FullBox`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Axes.ApplyStyle(AxesStyle.Matlab);
foreach (IAxis3D axis in new[] { plot.Axes.XAxis, plot.Axes.YAxis, plot.Axes.ZAxis })
    axis.TickDirection = TickDirection.Both;
plot.Axes.DefaultGrid.BoxStyle = BoxStyle.Full;
```

<a id="axes-selective-grid"></a>

## Grade só em alguns eixos

Liga e desliga cada grade (XMajor, ZMajor, XMinor...).

<img src="../images/cookbook/axes-selective-grid.png" alt="Grade só em alguns eixos">

<sub>[PNG](../images/cookbook/axes-selective-grid.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.SelectiveGrid`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.DefaultGrid.ZMajor = false;
plot.Axes.DefaultGrid.XMinor = true;
plot.Axes.DefaultGrid.YMinor = true;
```

<a id="axes-limits-and-labels"></a>

## Limites e rótulos

SetLimits fixa a caixa (o autoscale não muda mais esses eixos).

<img src="../images/cookbook/axes-limits-and-labels.png" alt="Limites e rótulos">

<sub>[PNG](../images/cookbook/axes-limits-and-labels.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.LimitsAndLabels`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLimitsZ(-10, 10);
plot.Axes.SetLabels("Raio [m]", "Profundidade [m]", "Intensidade [lux]");
```

<a id="axes-equal-scale"></a>

## Escala igual

EqualScale: uma unidade de dado tem o mesmo comprimento em X, Y e Z (MATLAB: axis equal).

<img src="../images/cookbook/axes-equal-scale.png" alt="Escala igual">

<sub>[PNG](../images/cookbook/axes-equal-scale.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.EqualScale`</sub>

```cs
plot.Add.Function((x, y) => 0.3 * Math.Sin(x) * Math.Cos(y), 0, 12, 0, 4, 80, 30);
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.EqualScale = true;
```

<a id="axes-frameless"></a>

## Sem eixos

Frameless esconde eixos e grades e reduz as margens: só os plottables.

<img src="../images/cookbook/axes-frameless.png" alt="Sem eixos">

<sub>[PNG](../images/cookbook/axes-frameless.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `AxesRecipes.Frameless`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Axes.Frameless();
```

---

← [Pontos e linhas](scatter.md) · [Índice do cookbook](README.md) · [Câmera e vistas](camera.md) →
