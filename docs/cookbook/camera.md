[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Câmera e vistas

Vistas predefinidas, octantes, projeção ortográfica (padrão) ou perspectiva, preencher a janela ou caixa cúbica.

Receitas desta página:

- [Vista de cima (XY)](#camera-top-view)
- [Vista lateral (XZ)](#camera-side-view)
- [Octante (azimute e elevação)](#camera-from-below)
- [Perspectiva](#camera-perspective)
- [Caixa cúbica](#camera-cube-box)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="camera-top-view"></a>

## Vista de cima (XY)

SetView(ViewPreset.XY): olhando ao longo de -Z.

<img src="../images/cookbook/camera-top-view.png" alt="Vista de cima (XY)">

<sub>[PNG](../images/cookbook/camera-top-view.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.TopView`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Add.Colorbar(surface);
plot.SetView(ViewPreset.XY);
```

<a id="camera-side-view"></a>

## Vista lateral (XZ)

SetView(ViewPreset.XZ): perfil da superfície.

<img src="../images/cookbook/camera-side-view.png" alt="Vista lateral (XZ)">

<sub>[PNG](../images/cookbook/camera-side-view.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.SideView`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.SetView(ViewPreset.XZ);
```

<a id="camera-from-below"></a>

## Octante (azimute e elevação)

Camera.Azimuth/Elevation em graus; elevação negativa olha de baixo.

<img src="../images/cookbook/camera-from-below.png" alt="Octante (azimute e elevação)">

<sub>[PNG](../images/cookbook/camera-from-below.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.FromBelow`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Camera.Azimuth = 135;
plot.Camera.Elevation = -25;
```

<a id="camera-perspective"></a>

## Perspectiva

Camera.Orthographic = false (FieldOfView em graus).

<img src="../images/cookbook/camera-perspective.png" alt="Perspectiva">

<sub>[PNG](../images/cookbook/camera-perspective.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.Perspective`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Camera.Orthographic = false;
plot.Camera.FieldOfView = 40;
plot.Axes.FillMode = AxesFillMode.Cube;
```

<a id="camera-cube-box"></a>

## Caixa cúbica

FillMode.Cube mantém a caixa com proporções fixas, em vez de esticar para preencher a janela.

<img src="../images/cookbook/camera-cube-box.png" alt="Caixa cúbica">

<sub>[PNG](../images/cookbook/camera-cube-box.png) · fonte: [`AxesAndCamera.cs`](../../examples/Plot3D.Examples/Cookbook/AxesAndCamera.cs) → `CameraRecipes.CubeBox`</sub>

```cs
plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 50, 50);
plot.Axes.FillMode = AxesFillMode.Cube;
```

---

← [Eixos, ticks e grades](axes.md) · [Índice do cookbook](README.md) · [Iluminação](lighting.md) →
