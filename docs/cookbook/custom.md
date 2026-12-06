[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Plottables customizados

Como criar um plottable novo herdando de Plottable3DBase. O código completo do Quiver3D está em examples/Plot3D.Examples/Quiver3D.cs.

Receitas desta página:

- [Quiver3D: campo de velocidade de um vórtice](#custom-vortex-quiver)
- [Vórtice de Biot–Savart: setas em pixels](#custom-biot-savart-pixels)
- [Vórtice de Biot–Savart: setas na escala do modelo](#custom-biot-savart-data)
- [Bolhas 5D: x, y, z, cor e tamanho](#custom-bubbles)
- [Vórtice de Biot–Savart: pixels proporcionais a |u|](#custom-biot-savart-pixels-by-magnitude)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="custom-vortex-quiver"></a>

## Quiver3D: campo de velocidade de um vórtice

Plottable do usuário (setas coloridas por |u|) com hit test, hover e colorbar, adicionado com plot.Add.Plottable.

<img src="../images/cookbook/custom-vortex-quiver.png" alt="Quiver3D: campo de velocidade de um vórtice">

<sub>[PNG](../images/cookbook/custom-vortex-quiver.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.VortexQuiver`</sub>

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
quiver.LegendText = "Velocidade";
quiver.IsHighlightEnabled = true;

var filament = plot.Add.ScatterLine(new[] { 0.0, 0.0 }, new[] { 0.0, 0.0 }, new[] { -0.2, 2.2 }, Colors.Red);
filament.LineWidth = 4;
filament.LegendText = "Filamento";

plot.Add.Colorbar(quiver, "|u|");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.EqualScale = true;
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
plot.Camera.Azimuth = -35;
plot.Camera.Elevation = 40;
```

<a id="custom-biot-savart-pixels"></a>

## Vórtice de Biot–Savart: setas em pixels

Quiver3D com SizeMode = Pixels: todas as setas têm 18 px na tela, em qualquer zoom; a cor mostra |u| = Γ/(2πr). Sem setas dentro do raio mínimo.

<img src="../images/cookbook/custom-biot-savart-pixels.png" alt="Vórtice de Biot–Savart: setas em pixels">

<sub>[PNG](../images/cookbook/custom-biot-savart-pixels.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.BiotSavartPixels`</sub>

```cs
Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
quiver.SizeMode = ArrowSizeMode.Pixels;
quiver.ArrowLengthPx = 18;
```

<a id="custom-biot-savart-data"></a>

## Vórtice de Biot–Savart: setas na escala do modelo

Quiver3D com SizeMode = Data: comprimento = |u| × Scale em unidades do gráfico (cresce com o zoom e cai com 1/r); o raio mínimo limita a seta mais longa.

<img src="../images/cookbook/custom-biot-savart-data.png" alt="Vórtice de Biot–Savart: setas na escala do modelo">

<sub>[PNG](../images/cookbook/custom-biot-savart-data.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.BiotSavartData`</sub>

```cs
Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
quiver.SizeMode = ArrowSizeMode.Data;
quiver.Scale = 0.6;   // the longest arrow (at the minimum radius) is |u|max × 0.6 ≈ 0.32 units
```

<a id="custom-bubbles"></a>

## Bolhas 5D: x, y, z, cor e tamanho

Bubble3D (plottable do usuário): uma esfera iluminada por amostra; a cor mostra um valor e o volume outro. Raios em fração da caixa, redondos com eixos de unidades diferentes.

<img src="../images/cookbook/custom-bubbles.png" alt="Bolhas 5D: x, y, z, cor e tamanho">

<sub>[PNG](../images/cookbook/custom-bubbles.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.Bubbles`</sub>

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
bubbles.LegendText = "Cidades (volume proporcional à população)";
bubbles.IsHighlightEnabled = true;
plot.Add.Colorbar(bubbles, "Temperatura [°C]");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x [km]", "y [km]", "altitude [m]");
plot.Legend.IsVisible = true;
plot.Legend.Alignment = Alignment.UpperLeft;
plot.Camera.Azimuth = -40;
plot.Camera.Elevation = 25;
```

<a id="custom-biot-savart-pixels-by-magnitude"></a>

## Vórtice de Biot–Savart: pixels proporcionais a |u|

Quiver3D com SizeMode = Pixels e PixelLengthByMagnitude: a seta mais rápida tem 28 px e as outras |u|/|u|max disso, em qualquer zoom.

<img src="../images/cookbook/custom-biot-savart-pixels-by-magnitude.png" alt="Vórtice de Biot–Savart: pixels proporcionais a |u|">

<sub>[PNG](../images/cookbook/custom-biot-savart-pixels-by-magnitude.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `CustomPlottables.BiotSavartPixelsByMagnitude`</sub>

```cs
Quiver3D quiver = BiotSavartVortex(plot, gamma: 1.0, minRadius: 0.3);
quiver.SizeMode = ArrowSizeMode.Pixels;
quiver.ArrowLengthPx = 28;
quiver.PixelLengthByMagnitude = true;
```

---

← [Legenda e colorbar](legend-colorbar.md) · [Índice do cookbook](README.md) · [CFD e geometria](cfd.md) →
