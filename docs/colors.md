[Home](README.md) · [Getting started](getting-started.md) · [Cookbook](cookbook/README.md) · [Plottables](plottables.md) · **Colors** · [Axes](axes.md) · [Lighting](lighting.md) · [Interaction](interaction.md) · [Headless](headless.md) · [Avalonia](avalonia.md) · [Blazor](blazor.md) · [Rendering & export](rendering.md) · [Custom plottables](custom-plottables.md) · [CFD](cfd.md) · [Architecture](architecture.md)

# Colormaps and palettes

Plot3D has two kinds of color sets, both with the same colors as ScottPlot 5:

- A **colormap** (`IColormap`) maps a number to a color. Surfaces, colored scatter lines and colorbars use one to show
  values: height by default, or any scalar you give them.
- A **palette** (`IPalette`) is a short list of distinct colors for categorical data: new plottables take its colors in
  turn, one per series.

## Using a colormap

```csharp
using Plot3D.Colormaps;

var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
surface.Colormap = new Turbo();                         // any IColormap
surface.ColormapRange = new CoordinateRange(-8, 8);     // optional: pin the values of the end colors
plot.Add.Colorbar(surface, "z");
```

Every plottable with a `Colormap` property accepts any of them: `Surface3D`, `ExpressionSurface3D`,
`ParametricSurface3D` (also with `ColorValues`), `TriSurface3D` and `Scatter3D`. New surfaces start with
`Colormap.Default` (Viridis), which you can change once for the whole application.

### Built-in colormaps

<img src="images/cookbook/colors-sequential.png" width="640" alt="Sequential colormaps">

**Sequential** (low to high in one direction, the right choice for most data): `Viridis`, `Plasma`, `Inferno`,
`Magma`, `Grayscale`, `GrayscaleReversed`, `Blues`, `Greens`, `Algae`, `Amp`, `Deep`, `Dense`, `Haline`, `Ice`, `Matter`,
`Rain`, `Solar`, `Speed`, `Tempo`, `Thermal`, `Turbid`.

<img src="images/cookbook/colors-diverging-and-others.png" width="640" alt="Diverging, cyclic and rainbow colormaps">

**Diverging** (values around a center, such as anomalies, errors or pressure coefficients): `Balance`, `Curl`, `Delta`,
`Diff`, `Tarn`. **Cyclic** (angles, phases): `Phase`. **Special ranges**: `Topo` (bathymetry and topography, with the
break at the middle) and `Oxy` (with distinct ends). **Rainbow**: `Jet`, `Turbo`, `MellowRainbow`.

### Choosing one

| Your data | Use | Why |
|---|---|---|
| a quantity from low to high | `Viridis` (default), `Plasma`, `Inferno`, `Magma` | perceptually uniform: equal steps in value look like equal steps in color, also in grayscale and for color-blind readers |
| values above and below a reference | a diverging map (`Balance`, `Curl`) with a symmetric `ColormapRange` | the reference value lands on the neutral middle color |
| angles or phases | `Phase` | the two ends meet, so 0° and 360° look the same |
| many distinct levels to tell apart | `Turbo` or `MellowRainbow` | more distinct hues; prefer them to `Jet`, whose bright bands suggest features that are not in the data |

<table><tr>
<td><img src="images/cookbook/colors-diverging.png" width="380" alt="diverging colormap"><br><sub>diverging map, centered range</sub></td>
<td><img src="images/cookbook/colors-custom-stepped.png" width="380" alt="stepped colormap"><br><sub>custom map with hard steps</sub></td>
</tr></table>

To read values against the colorbar, turn lighting off (`IsLit = false`): lighting darkens tilted faces, so a shaded
color no longer matches the colorbar exactly (see [Lighting](lighting.md)).

### Reversed and custom colormaps

```csharp
surface.Colormap = new Reversed(new Inferno());                    // any colormap, run backwards

surface.Colormap = Colormap.FromColors(                             // your own colors, evenly spaced
    new[] { "#2b83ba", "#abdda4", "#ffffbf", "#fdae61", "#d7191c" },
    smooth: false);                                                 // false: one band per color, like filled contours

IColormap[] all = Colormap.GetColormaps();                          // every built-in colormap (for a picker)
```

`Colormap.FromColors` also takes `Color[]`. To write a colormap from scratch, implement `IColormap`: a `Name` and
`Color GetColor(double fraction)` for a fraction in [0, 1].

## Using a palette

```csharp
using Plot3D.Palettes;

plot.Add.Palette = new ColorblindFriendly();   // the colors new plottables get, in turn
var a = plot.Add.ScatterLine(xs, ys, za);      // first color
var b = plot.Add.ScatterLine(xs, ys, zb);      // second color

Palette.Default = new Category20();            // for every new plot
Color third = plot.Add.Palette.GetColor(2);    // pick colors yourself
```

<img src="images/cookbook/colors-all-palettes.png" width="640" alt="All palettes">

Built-in palettes: `Amber`, `Aurora`, `Building`, `Category10` (the default), `Category20`, `ColorblindFriendly`,
`ColorblindFriendlyDark`, `Dark`, `DarkPastel`, `Frost`, `LightOcean`, `LightSpectrum`, `Microcharts`, `Nero`, `Nord`,
`Normal`, `OneHalf`, `OneHalfDark`, `PastelWheel`, `Penumbra`, `PolarNight`, `Redness`, `SnowStorm`, `SummerSplash`,
`Tsitsulin`. Some (`Nord`, `OneHalfDark`, `SnowStorm`, `ColorblindFriendlyDark`) are designed for dark backgrounds.

`Palette.GetPalettes()` lists them all, `Palette.FromColors(...)` makes one from your colors, and `GetColor(i)` wraps
around when `i` is past the last color.

## In the demos

The property inspectors (web, WinForms) list every colormap in a drop-down for any `Colormap` property, so you can try
them on any recipe in the [live demo](https://juliosfernandes.github.io/Plot3D/).

Recipes: [Colormaps and palettes](cookbook/colors.md).

## Credits

The color tables come from ScottPlot 5 (MIT), which collected them from their original authors: Viridis, Plasma,
Inferno and Magma by Nathaniel J. Smith, Stefan van der Walt and Eric Firing (CC0); the cmocean colormaps by Kristen
Thyng (MIT); Turbo by Google (Apache 2.0); Category10 and Category20 from Vega/D3 (BSD); and the others as noted in
each source file in `src/Plot3D/Colormaps` and `src/Plot3D/Palettes`.
