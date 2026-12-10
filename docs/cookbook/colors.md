[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Colormaps and palettes

The 32 colormaps and 25 palettes of ScottPlot 5, reversed and custom colormaps, and choosing the colors new plottables get.

Recipes on this page:

- [Sequential colormaps](#colors-sequential)
- [Diverging, cyclic and rainbow colormaps](#colors-diverging-and-others)
- [Diverging colormap with a centered range](#colors-diverging)
- [Reversed colormap](#colors-reversed-colormap)
- [Custom colormap with hard steps](#colors-custom-stepped)
- [Palettes](#colors-all-palettes)
- [Choosing the palette of new plottables](#colors-using-apalette)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="colors-sequential"></a>

## Sequential colormaps

Low to high in one direction: the right choice for most data. Viridis (the default), Plasma, Inferno and Magma are perceptually uniform; the others come from cmocean.

<img src="../images/cookbook/colors-sequential.png" alt="Sequential colormaps">

<sub>[PNG](../images/cookbook/colors-sequential.png) · source: [`ColorsAndPalettes.cs`](../../src/tests/Plot3D.Examples/Cookbook/ColorsAndPalettes.cs) → `ColorsAndPalettes.Sequential`</sub>

```cs
IColormap[] colormaps =
{
    new Viridis(), new Plasma(), new Inferno(), new Magma(), new Grayscale(), new GrayscaleReversed(),
    new Blues(), new Greens(), new Algae(), new Amp(), new Deep(), new Dense(), new Haline(), new Ice(),
    new Matter(), new Rain(), new Solar(), new Speed(), new Tempo(), new Thermal(), new Turbid(),
};
Swatches.Colormaps(plot, colormaps);
```

<a id="colors-diverging-and-others"></a>

## Diverging, cyclic and rainbow colormaps

Diverging maps (Balance, Curl, Delta, Diff, Tarn) for values around a center; Phase for angles; Topo and Oxy for special ranges; Jet, Turbo and Mellow Rainbow when you need many distinct hues.

<img src="../images/cookbook/colors-diverging-and-others.png" alt="Diverging, cyclic and rainbow colormaps">

<sub>[PNG](../images/cookbook/colors-diverging-and-others.png) · source: [`ColorsAndPalettes.cs`](../../src/tests/Plot3D.Examples/Cookbook/ColorsAndPalettes.cs) → `ColorsAndPalettes.DivergingAndOthers`</sub>

```cs
IColormap[] colormaps =
{
    new Balance(), new Curl(), new Delta(), new Diff(), new Tarn(), new Phase(),
    new Topo(), new Oxy(), new Jet(), new Turbo(), new MellowRainbow(),
};
Swatches.Colormaps(plot, colormaps);
```

<a id="colors-diverging"></a>

## Diverging colormap with a centered range

A diverging colormap on a symmetric ColormapRange puts zero at the neutral middle color: positive and negative values read at a glance.

<img src="../images/cookbook/colors-diverging.png" alt="Diverging colormap with a centered range">

<sub>[PNG](../images/cookbook/colors-diverging.png) · source: [`ColorsAndPalettes.cs`](../../src/tests/Plot3D.Examples/Cookbook/ColorsAndPalettes.cs) → `ColorsAndPalettes.Diverging`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
surface.Colormap = new Balance();
surface.ColormapRange = new CoordinateRange(-8, 8);
surface.IsLit = false;
plot.Add.Colorbar(surface, "z");
plot.SetView(ViewPreset.XY);
```

<a id="colors-reversed-colormap"></a>

## Reversed colormap

new Reversed(colormap) runs any colormap backwards; here Inferno with bright valleys and dark peaks.

<img src="../images/cookbook/colors-reversed-colormap.png" alt="Reversed colormap">

<sub>[PNG](../images/cookbook/colors-reversed-colormap.png) · source: [`ColorsAndPalettes.cs`](../../src/tests/Plot3D.Examples/Cookbook/ColorsAndPalettes.cs) → `ColorsAndPalettes.ReversedColormap`</sub>

```cs
var surface = plot.Add.Function(SampleData.Sinc, -10, 10, -10, 10, 60, 60);
surface.Colormap = new Reversed(new Inferno());
plot.Add.Colorbar(surface, "z");
```

<a id="colors-custom-stepped"></a>

## Custom colormap with hard steps

Colormap.FromColors(colors, smooth: false) makes one band per color, like filled contours; smooth: true interpolates between them.

<img src="../images/cookbook/colors-custom-stepped.png" alt="Custom colormap with hard steps">

<sub>[PNG](../images/cookbook/colors-custom-stepped.png) · source: [`ColorsAndPalettes.cs`](../../src/tests/Plot3D.Examples/Cookbook/ColorsAndPalettes.cs) → `ColorsAndPalettes.CustomStepped`</sub>

```cs
var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 150, 150);
surface.Colormap = Colormap.FromColors(new[] { "#2b83ba", "#abdda4", "#ffffbf", "#fdae61", "#d7191c" }, smooth: false);
plot.Add.Colorbar(surface, "z");
```

<a id="colors-all-palettes"></a>

## Palettes

All 25 palettes. A palette is a list of distinct colors for categorical data: one color per series.

<img src="../images/cookbook/colors-all-palettes.png" alt="Palettes">

<sub>[PNG](../images/cookbook/colors-all-palettes.png) · source: [`ColorsAndPalettes.cs`](../../src/tests/Plot3D.Examples/Cookbook/ColorsAndPalettes.cs) → `ColorsAndPalettes.AllPalettes`</sub>

```cs
Swatches.Palettes(plot, Palette.GetPalettes());
```

<a id="colors-using-apalette"></a>

## Choosing the palette of new plottables

plot.Add.Palette sets the colors new plottables get in turn; Palette.Default changes it for every new plot.

<img src="../images/cookbook/colors-using-apalette.png" alt="Choosing the palette of new plottables">

<sub>[PNG](../images/cookbook/colors-using-apalette.png) · source: [`ColorsAndPalettes.cs`](../../src/tests/Plot3D.Examples/Cookbook/ColorsAndPalettes.cs) → `ColorsAndPalettes.UsingAPalette`</sub>

```cs
plot.Add.Palette = new Plot3D.Palettes.Dark();
for (int k = 0; k < 7; k++)
{
    int n = 200;
    var xs = new double[n];
    var ys = new double[n];
    var zs = new double[n];
    for (int i = 0; i < n; i++)
    {
        double t = 4 * Math.PI * i / (n - 1);
        double r = 1 + 0.35 * k;
        xs[i] = r * Math.Cos(t + k);
        ys[i] = r * Math.Sin(t + k);
        zs[i] = t / (2 * Math.PI);
    }
    var helix = plot.Add.ScatterLine(xs, ys, zs);   // color: the next one in the palette
    helix.LineWidth = 3;
    helix.LegendText = "series " + (k + 1);
}
plot.Legend.IsVisible = true;
```

---

← [Legend and colorbar](legend-colorbar.md) · [Cookbook index](README.md) · [Custom plottables](custom.md) →
