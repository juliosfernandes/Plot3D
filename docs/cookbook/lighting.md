[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Iluminação

Uma luz direcional (plot.Lighting) presa à câmera ou fixa na cena, luz ambiente por superfície e superfícies sem iluminação.

Receitas desta página:

- [Luz padrão (camlight right)](#lighting-default)
- [Farol (headlight)](#lighting-headlight)
- [Luz rasante](#lighting-grazing)
- [Luz fixa na cena](#lighting-fixed-in-scene)
- [Luz ambiente](#lighting-ambient)
- [Sem iluminação](#lighting-unlit)
- [Colormap com e sem luz](#lighting-colormap-lit-vs-unlit)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="lighting-default"></a>

## Luz padrão (camlight right)

A luz acompanha a câmera, 30° à direita e 30° acima da direção de visão, como o camlight right do MATLAB.

<img src="../images/cookbook/lighting-default.png" alt="Luz padrão (camlight right)">

<sub>[PNG](../images/cookbook/lighting-default.png) · fonte: [`Lighting.cs`](../../examples/Plot3D.Examples/Cookbook/Lighting.cs) → `LightingRecipes.Default`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 60, 60);
surface.SolidColor = new Color(0, 114, 189);
plot.Camera.Elevation = 20;
```

<a id="lighting-headlight"></a>

## Farol (headlight)

AzimuthOffset = ElevationOffset = 0: luz na direção da câmera; faces de frente ficam todas claras.

<img src="../images/cookbook/lighting-headlight.png" alt="Farol (headlight)">

<sub>[PNG](../images/cookbook/lighting-headlight.png) · fonte: [`Lighting.cs`](../../examples/Plot3D.Examples/Cookbook/Lighting.cs) → `LightingRecipes.Headlight`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 60, 60);
surface.SolidColor = new Color(0, 114, 189);
plot.Lighting.AzimuthOffset = 0;
plot.Lighting.ElevationOffset = 0;
plot.Camera.Elevation = 20;
```

<a id="lighting-grazing"></a>

## Luz rasante

Ângulos grandes realçam o relevo (útil para superfícies quase planas).

<img src="../images/cookbook/lighting-grazing.png" alt="Luz rasante">

<sub>[PNG](../images/cookbook/lighting-grazing.png) · fonte: [`Lighting.cs`](../../examples/Plot3D.Examples/Cookbook/Lighting.cs) → `LightingRecipes.Grazing`</sub>

```cs
var surface = plot.Add.Function((x, y) => 0.12 * Math.Sin(2 * x) * Math.Cos(1.5 * y) + 0.04 * Math.Sin(3 * x + 2 * y), -3, 3, -3, 3, 90, 90);
surface.SolidColor = new Color(200, 170, 120);
surface.Ambient = 0.2f;
plot.Lighting.AzimuthOffset = 60;
plot.Lighting.ElevationOffset = 15;
plot.Camera.Elevation = 45;
```

<a id="lighting-fixed-in-scene"></a>

## Luz fixa na cena

Lighting.SetFixed(azimute, elevação): a luz não acompanha a câmera, então o sombreado muda ao girar (aqui, luz vindo de +x).

<img src="../images/cookbook/lighting-fixed-in-scene.png" alt="Luz fixa na cena">

<sub>[PNG](../images/cookbook/lighting-fixed-in-scene.png) · fonte: [`Lighting.cs`](../../examples/Plot3D.Examples/Cookbook/Lighting.cs) → `LightingRecipes.FixedInScene`</sub>

```cs
var sphere = plot.Add.Sphere(new Coordinates3D(-1.3, 0, 0), 1, 48, 32);
sphere.SolidColor = new Color(214, 39, 40);
sphere.ShowEdges = false;
sphere.Ambient = 0.15f;
var torus = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
    1.4 + (0.8 + 0.3 * Math.Cos(v)) * Math.Cos(u), (0.8 + 0.3 * Math.Cos(v)) * Math.Sin(u), 0.3 * Math.Sin(v)),
    0, 2 * Math.PI, 0, 2 * Math.PI, 64, 24);
torus.SolidColor = new Color(44, 160, 44);
torus.ShowEdges = false;
torus.Ambient = 0.15f;
plot.Lighting.SetFixed(0, 20);
plot.Axes.Frameless();
plot.Axes.EqualScale = true;
plot.Axes.FillMode = AxesFillMode.Cube;
```

<a id="lighting-ambient"></a>

## Luz ambiente

Ambient por superfície: 0.1 (sombras fortes, à esquerda) e 0.8 (quase sem sombreado, à direita).

<img src="../images/cookbook/lighting-ambient.png" alt="Luz ambiente">

<sub>[PNG](../images/cookbook/lighting-ambient.png) · fonte: [`Lighting.cs`](../../examples/Plot3D.Examples/Cookbook/Lighting.cs) → `LightingRecipes.Ambient`</sub>

```cs
var dark = plot.Add.Function((x, y) => SampleData.Peaks(x + 3.5, y), -6.5, -0.5, -3, 3, 50, 50);
dark.SolidColor = new Color(255, 127, 14);
dark.Ambient = 0.1f;
dark.LegendText = "Ambient = 0.1";
var soft = plot.Add.Function((x, y) => SampleData.Peaks(x - 3.5, y), 0.5, 6.5, -3, 3, 50, 50);
soft.SolidColor = new Color(255, 127, 14);
soft.Ambient = 0.8f;
soft.LegendText = "Ambient = 0.8";
plot.Legend.IsVisible = true;
```

<a id="lighting-unlit"></a>

## Sem iluminação

IsLit = false desenha as cores do colormap sem sombreado: a cor de cada ponto bate exatamente com a colorbar.

<img src="../images/cookbook/lighting-unlit.png" alt="Sem iluminação">

<sub>[PNG](../images/cookbook/lighting-unlit.png) · fonte: [`Lighting.cs`](../../examples/Plot3D.Examples/Cookbook/Lighting.cs) → `LightingRecipes.Unlit`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 60, 60);
surface.Colormap = new Jet();
surface.IsLit = false;
plot.Add.Colorbar(surface, "z");
```

<a id="lighting-colormap-lit-vs-unlit"></a>

## Colormap com e sem luz

A iluminação escurece as faces inclinadas e altera a leitura das cores; à esquerda com luz, à direita sem.

<img src="../images/cookbook/lighting-colormap-lit-vs-unlit.png" alt="Colormap com e sem luz">

<sub>[PNG](../images/cookbook/lighting-colormap-lit-vs-unlit.png) · fonte: [`Lighting.cs`](../../examples/Plot3D.Examples/Cookbook/Lighting.cs) → `LightingRecipes.ColormapLitVsUnlit`</sub>

```cs
var lit = plot.Add.Function((x, y) => SampleData.Peaks(x + 3.5, y), -6.5, -0.5, -3, 3, 50, 50);
lit.Colormap = new Viridis();
lit.LegendText = "IsLit = true";
var unlit = plot.Add.Function((x, y) => SampleData.Peaks(x - 3.5, y), 0.5, 6.5, -3, 3, 50, 50);
unlit.Colormap = new Viridis();
unlit.IsLit = false;
unlit.LegendText = "IsLit = false";
plot.Legend.IsVisible = true;
```

---

← [Câmera e vistas](camera.md) · [Índice do cookbook](README.md) · [Textos](text.md) →
