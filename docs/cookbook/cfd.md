[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# CFD e geometria

Geometrias com escala preservada (EqualScale + Cube), sem eixos, coloridas por um campo escalar.

Receitas desta página:

- [Asa NACA 0012 com Cp](#cfd-wing-pressure)
- [Corpo com malha de painéis](#cfd-panel-body)
- [Camadas transparentes](#cfd-transparent-layers)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="cfd-wing-pressure"></a>

## Asa NACA 0012 com Cp

Grade (corda × envergadura, as duas semiasas) com ColorValues = Cp; o Cp é ilustrativo (aerofólio fino × carga elíptica).

<img src="../images/cookbook/cfd-wing-pressure.png" alt="Asa NACA 0012 com Cp">

<sub>[PNG](../images/cookbook/cfd-wing-pressure.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `Cfd.WingPressure`</sub>

```cs
const double span = 3, alpha = 6 * Math.PI / 180;
const int nu = 81, nv = 81;
var xs = new double[nu, nv];
var ys = new double[nu, nv];
var zs = new double[nu, nv];
var cp = new double[nu, nv];
for (int i = 0; i < nu; i++)
{
    double u = 2 * Math.PI * i / (nu - 1);          // cosine spacing: upper TE → LE → lower TE
    double x = 0.5 * (1 + Math.Cos(u));
    bool upper = u <= Math.PI;
    double yt = 0.6 * (0.2969 * Math.Sqrt(x) - 0.1260 * x - 0.3516 * x * x + 0.2843 * x * x * x - 0.1036 * x * x * x * x);
    for (int j = 0; j < nv; j++)
    {
        double s = 2.0 * j / (nv - 1) - 1, eta = Math.Abs(s);   // -1 (left tip) .. 1 (right tip)
        double chord = 1 - 0.45 * eta, sweep = 0.35 * eta;
        double tip = Math.Sqrt(Math.Max(0, 1 - Math.Pow(eta, 8)));   // closes the tip
        xs[i, j] = sweep + chord * x;
        ys[i, j] = span * s;
        zs[i, j] = (upper ? 1 : -1) * yt * chord * tip;

        double xc = Math.Max(x, 2e-3);
        double loading = 4 * alpha * Math.Sqrt((1 - xc) / xc) * Math.Sqrt(Math.Max(0, 1 - eta * eta));
        double value = -0.5 * yt / 0.06 + (upper ? -0.5 : 0.5) * loading;
        cp[i, j] = Math.Max(-3, Math.Min(1, value));
    }
}

var wing = plot.Add.ParametricSurface(xs, ys, zs);
wing.ColorValues = cp;
wing.Colormap = new Jet();
wing.ShowEdges = false;
wing.IsHighlightEnabled = true;
plot.Add.Colorbar(wing, "Cp");
plot.Title("NACA 0012, α = 6° (Cp ilustrativo)");
plot.Axes.Frameless();
plot.Axes.EqualScale = true;
plot.Axes.FillMode = AxesFillMode.Cube;
plot.Camera.Azimuth = -140;
plot.Camera.Elevation = 28;
```

<a id="cfd-panel-body"></a>

## Corpo com malha de painéis

Elipsoide 4 × 1 × 0.5 com as arestas dos painéis e uma esfera de referência: a escala é preservada.

<img src="../images/cookbook/cfd-panel-body.png" alt="Corpo com malha de painéis">

<sub>[PNG](../images/cookbook/cfd-panel-body.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `Cfd.PanelBody`</sub>

```cs
var body = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
    4 * Math.Cos(u) * Math.Sin(v), Math.Sin(u) * Math.Sin(v), 0.5 * Math.Cos(v)),
    0, 2 * Math.PI, 0, Math.PI, 48, 24);
body.SolidColor = new Color(200, 205, 215);
body.EdgeLineStyle.Color = new Color(0, 0, 0, 140);

var sphere = plot.Add.Sphere(new Coordinates3D(0, 2.5, 0), 0.5, 32, 16);
sphere.SolidColor = new Color(214, 39, 40);
sphere.ShowEdges = false;

plot.Axes.Frameless();
plot.Axes.EqualScale = true;
plot.Axes.FillMode = AxesFillMode.Cube;
plot.Camera.Azimuth = -50;
plot.Camera.Elevation = 25;
```

<a id="cfd-transparent-layers"></a>

## Camadas transparentes

Superfície opaca + duas translúcidas com arestas, ordenadas por profundidade a cada quadro.

<img src="../images/cookbook/cfd-transparent-layers.png" alt="Camadas transparentes">

<sub>[PNG](../images/cookbook/cfd-transparent-layers.png) · fonte: [`TextLegendCustomCfd.cs`](../../examples/Plot3D.Examples/Cookbook/TextLegendCustomCfd.cs) → `Cfd.TransparentLayers`</sub>

```cs
var bottom = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 40, 40);
bottom.ShowEdges = false;

var plane = plot.Add.Function((x, y) => 2 + 0.25 * x, -3, 3, -3, 3, 16, 16);
plane.SolidColor = new Color(214, 39, 40);
plane.Opacity = 0.35f;
plane.ShowEdges = true;
plane.EdgeLineStyle.Color = new Color(120, 0, 0, 120);
plane.LegendText = "Plano (35%)";

var cap = plot.Add.Function((x, y) => 6 - 0.15 * (x * x + y * y), -3, 3, -3, 3, 24, 24);
cap.SolidColor = new Color(31, 119, 180);
cap.Opacity = 0.3f;
cap.ShowEdges = true;
cap.EdgeLineStyle.Color = new Color(0, 40, 90, 110);
cap.LegendText = "Paraboloide (30%)";

plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Legend.IsVisible = true;
plot.Camera.Elevation = 25;
```

---

← [Plottables customizados](custom.md) · [Índice do cookbook](README.md) · [Funções digitadas](expression.md) →
