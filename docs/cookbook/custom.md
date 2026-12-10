[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Custom plottables

How to create a new plottable by deriving from Plottable3DBase. The full Quiver3D source is in src/tests/Plot3D.Examples/Quiver3D.cs.

Recipes on this page:

- [Quiver3D: velocity field of a vortex](#custom-vortex-quiver)
- [Biot–Savart vortex: arrows in pixels](#custom-biot-savart-pixels)
- [Biot–Savart vortex: arrows in model units](#custom-biot-savart-data)
- [5D bubbles: x, y, z, color and size](#custom-bubbles)
- [Biot–Savart vortex: pixels proportional to |u|](#custom-biot-savart-pixels-by-magnitude)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="custom-vortex-quiver"></a>

## Quiver3D: velocity field of a vortex

A user plottable (arrows colored by |u|) with hit testing, hover and a colorbar, added with plot.Add.Plottable.

<img src="../images/cookbook/custom-vortex-quiver.png" alt="Quiver3D: velocity field of a vortex">

<sub>[PNG](../images/cookbook/custom-vortex-quiver.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.VortexQuiver`</sub>

```cs
// straight vortex filament along z (regularized core) + uniform flow along x
const double gamma = 2 * Math.PI, uInf = 0.25, core = 0.3;
var origins = new List<Coordinates3D>();
var vectors = new List<Coordinates3D>();
for (double x = -2; x <= 2.001; x += 0.5)
    for (double y = -2; y <= 2.001; y += 0.5)
        for (double z = 0; z <= 2.001; z += 1)
        {
            double k = gamma / (2 * Math.PI * (x * x + y * y + core * core));
            origins.Add(new Coordinates3D(x, y, z));
            vectors.Add(new Coordinates3D(-k * y + uInf, k * x, 0));
        }

var quiver = plot.Add.Plottable(new Quiver3D(origins.ToArray(), vectors.ToArray()) { Scale = 0.35 });
quiver.LegendText = "Velocity";
quiver.IsHighlightEnabled = true;

var filament = plot.Add.ScatterLine(new[] { 0.0, 0.0 }, new[] { 0.0, 0.0 }, new[] { -0.2, 2.2 }, Colors.Red);
filament.LineWidth = 4;
filament.LegendText = "Filament";

plot.Add.Colorbar(quiver, "|u|");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.EqualScale = true;
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
plot.Camera.Azimuth = -35;
plot.Camera.Elevation = 40;
```

<a id="custom-biot-savart-pixels"></a>

## Biot–Savart vortex: arrows in pixels

Quiver3D with SizeMode = Pixels: every arrow is 18 px on screen at any zoom; color shows |u| = Γ/(2πr). No arrows inside the minimum radius.

<img src="../images/cookbook/custom-biot-savart-pixels.png" alt="Biot–Savart vortex: arrows in pixels">

<sub>[PNG](../images/cookbook/custom-biot-savart-pixels.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.BiotSavartPixels`</sub>

```cs
Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
quiver.SizeMode = ArrowSizeMode.Pixels;
quiver.ArrowLengthPx = 18;
```

<a id="custom-biot-savart-data"></a>

## Biot–Savart vortex: arrows in model units

Quiver3D with SizeMode = Data: length = |u| × Scale in plot units (grows with zoom, falls off as 1/r); the minimum radius caps the longest arrow.

<img src="../images/cookbook/custom-biot-savart-data.png" alt="Biot–Savart vortex: arrows in model units">

<sub>[PNG](../images/cookbook/custom-biot-savart-data.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.BiotSavartData`</sub>

```cs
Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
quiver.SizeMode = ArrowSizeMode.Data;
quiver.Scale = 0.6;   // the longest arrow (at the minimum radius) is |u|max × 0.6 ≈ 0.32 units
```

<a id="custom-bubbles"></a>

## 5D bubbles: x, y, z, color and size

Bubble3D (a user plottable): one lit sphere per sample; color shows one value and volume another. Radii are a fraction of the box, so spheres stay round on axes with different units.

<img src="../images/cookbook/custom-bubbles.png" alt="5D bubbles: x, y, z, color and size">

<sub>[PNG](../images/cookbook/custom-bubbles.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.Bubbles`</sub>

```cs
// synthetic "cities": position (km, km, altitude m), temperature (color) and population (size)
var random = new Random(7);
int n = 70;
var centers = new Coordinates3D[n];
var temperature = new double[n];
var population = new double[n];
for (int i = 0; i < n; i++)
{
    double x = random.NextDouble() * 400, y = random.NextDouble() * 300;
    double altitude = 200 + 1400 * Math.Exp(-((x - 260) * (x - 260) + (y - 120) * (y - 120)) / 9000.0) + 120 * random.NextDouble();
    centers[i] = new Coordinates3D(x, y, altitude);
    temperature[i] = 30 - altitude / 160 + 2 * random.NextDouble();       // colder up the mountain
    population[i] = Math.Pow(10, 3 + 3 * random.NextDouble());            // 1 thousand to 1 million
}

var bubbles = plot.Add.Plottable(new Bubble3D(centers, temperature, population) { Colormap = new Jet() });
bubbles.LegendText = "Cities (volume proportional to population)";
bubbles.IsHighlightEnabled = true;
plot.Add.Colorbar(bubbles, "Temperature [°C]");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x [km]", "y [km]", "altitude [m]");
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
plot.Camera.Azimuth = -40;
plot.Camera.Elevation = 25;
```

<a id="custom-biot-savart-pixels-by-magnitude"></a>

## Biot–Savart vortex: pixels proportional to |u|

Quiver3D with SizeMode = Pixels and PixelLengthByMagnitude: the fastest arrow is 28 px and the others |u|/|u|max of that, at any zoom.

<img src="../images/cookbook/custom-biot-savart-pixels-by-magnitude.png" alt="Biot–Savart vortex: pixels proportional to |u|">

<sub>[PNG](../images/cookbook/custom-biot-savart-pixels-by-magnitude.png) · source: [`TextLegendCustomCfd.cs`](../../src/tests/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.BiotSavartPixelsByMagnitude`</sub>

```cs
Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
quiver.SizeMode = ArrowSizeMode.Pixels;
quiver.ArrowLengthPx = 28;
quiver.PixelLengthByMagnitude = true;
```

---

← [Colormaps and palettes](colors.md) · [Cookbook index](README.md) · [Mouse and keyboard](interaction.md) →
