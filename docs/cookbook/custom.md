[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Plottables customizados

Como criar um plottable novo herdando de Plottable3DBase. O código completo do Quiver3D está em examples/Plot3D.Examples/Quiver3D.cs.

Receitas desta página:

- [Quiver3D: campo de velocidade de um vórtice](#custom-vortex-quiver)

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

---

← [Legenda e colorbar](legend-colorbar.md) · [Índice do cookbook](README.md) · [CFD e geometria](cfd.md) →
