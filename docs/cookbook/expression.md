[Home](../README.md) · [Getting started](../getting-started.md) · **[Cookbook](README.md)** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Typed functions

ExpressionSurface3D: z = f(x, y) written as text ('sinc(sqrt(x^2 + y^2))') and compiled by AlgebraicParser; the expression, domain and resolution stay editable.

Recipes on this page:

- [Sombrero](#expression-sombrero)
- [Two-source interference](#expression-interference)
- [Three-armed spiral](#expression-spiral)
- [Ackley function](#expression-ackley)
- [Rastrigin function](#expression-rastrigin)
- [Himmelblau function](#expression-himmelblau)
- [Monkey saddle](#expression-monkey-saddle)
- [Polar rose](#expression-rose)
- [Dunes (creases with abs)](#expression-dunes)

Every recipe builds its plot the same way: `var plot = new Plot();`, then the code below, then `plot.AutoZoom();`. The demos ([web](https://juliosfernandes.github.io/Plot3D/), WinForms, Avalonia) run exactly this code.

<a id="expression-sombrero"></a>

## Sombrero

plot.Add.Expression('sinc(sqrt(x^2 + y^2))', -15, 15, -15, 15, 120): a central peak with decaying rings.

<img src="../images/cookbook/expression-sombrero.png" alt="Sombrero">

<sub>[PNG](../images/cookbook/expression-sombrero.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Sombrero`</sub>

```cs
Show(plot, "Sombrero (water drop)", new Viridis());
```

<a id="expression-interference"></a>

## Two-source interference

The sum of two radial sincs: constructive ridges and destructive valleys between the sources.

<img src="../images/cookbook/expression-interference.png" alt="Two-source interference">

<sub>[PNG](../images/cookbook/expression-interference.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Interference`</sub>

```cs
Show(plot, "Two-source interference", new Jet(), 40);
```

<a id="expression-spiral"></a>

## Three-armed spiral

atan2(y, x) gives the angle around the origin; the exponential fades the arms out toward the edges.

<img src="../images/cookbook/expression-spiral.png" alt="Three-armed spiral">

<sub>[PNG](../images/cookbook/expression-spiral.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Spiral`</sub>

```cs
Show(plot, "Three-armed spiral", new Viridis(), 50);
```

<a id="expression-ackley"></a>

## Ackley function

An optimization benchmark: a rippled plane with a deep funnel at the global minimum (0, 0).

<img src="../images/cookbook/expression-ackley.png" alt="Ackley function">

<sub>[PNG](../images/cookbook/expression-ackley.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Ackley`</sub>

```cs
Show(plot, "Ackley", new Jet());
```

<a id="expression-rastrigin"></a>

## Rastrigin function

A parabolic bowl covered with a regular grid of local minima (an 'egg crate').

<img src="../images/cookbook/expression-rastrigin.png" alt="Rastrigin function">

<sub>[PNG](../images/cookbook/expression-rastrigin.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Rastrigin`</sub>

```cs
Show(plot, "Rastrigin", new Viridis(), 45);
```

<a id="expression-himmelblau"></a>

## Himmelblau function

Four identical local minima; a clamped colormap range highlights the valleys.

<img src="../images/cookbook/expression-himmelblau.png" alt="Himmelblau function">

<sub>[PNG](../images/cookbook/expression-himmelblau.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Himmelblau`</sub>

```cs
ExpressionSurface3D surface = Show(plot, "Himmelblau", new Viridis(), 35);
surface.ColormapRange = new CoordinateRange(0, 200);
```

<a id="expression-monkey-saddle"></a>

## Monkey saddle

x^3 - 3xy^2: three alternating rises and dips.

<img src="../images/cookbook/expression-monkey-saddle.png" alt="Monkey saddle">

<sub>[PNG](../images/cookbook/expression-monkey-saddle.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.MonkeySaddle`</sub>

```cs
ExpressionSurface3D surface = Show(plot, "Monkey saddle", new Grayscale());
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 60);
```

<a id="expression-rose"></a>

## Polar rose

cos(5θ)·sin(r)·e^(-0.1r²): five petals growing from the center.

<img src="../images/cookbook/expression-rose.png" alt="Polar rose">

<sub>[PNG](../images/cookbook/expression-rose.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Rose`</sub>

```cs
Show(plot, "Polar rose", new Jet(), 45);
```

<a id="expression-dunes"></a>

## Dunes (creases with abs)

abs creates creases along x = 0 and y = 0; diamond-shaped waves.

<img src="../images/cookbook/expression-dunes.png" alt="Dunes (creases with abs)">

<sub>[PNG](../images/cookbook/expression-dunes.png) · source: [`Expressions.cs`](../../src/tests/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Dunes`</sub>

```cs
Show(plot, "Dunes (ridges with abs)", new Viridis(), 40);
```

---

← [Moving and rotating](transform.md) · [Cookbook index](README.md)
