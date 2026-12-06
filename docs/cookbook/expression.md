[Início](../README.md) · [Primeiros passos](../getting-started.md) · [Sem interface](../headless.md) · **[Cookbook](README.md)** · [Arquitetura](../architecture.md) · [Plottables](../plottables.md) · [Eixos](../axes.md) · [Iluminação](../lighting.md) · [Interação](../interaction.md) · [Avalonia](../avalonia.md) · [Navegador (Blazor)](../blazor.md) · [Renderização e exportação](../rendering.md) · [Plottables customizados](../custom-plottables.md) · [CFD](../cfd.md) · [Roadmap](../roadmap.md)

# Funções digitadas

ExpressionSurface3D: z = f(x, y) escrita como texto ('sinc(sqrt(x^2 + y^2))') e compilada pelo AlgebraicParser; expressão, domínio e resolução continuam editáveis.

Receitas desta página:

- [Sombrero](#expression-sombrero)
- [Interferência de duas fontes](#expression-interference)
- [Espiral de três braços](#expression-spiral)
- [Função de Ackley](#expression-ackley)
- [Função de Rastrigin](#expression-rastrigin)
- [Função de Himmelblau](#expression-himmelblau)
- [Sela de macaco](#expression-monkey-saddle)
- [Rosácea polar](#expression-rose)
- [Dunas (vincos com abs)](#expression-dunes)

Todas as receitas criam o plot da mesma forma: `var plot = new Plot();`, o código abaixo e depois `plot.AutoZoom();` (no demo, o menu **Exemplos** executa exatamente este código).

<a id="expression-sombrero"></a>

## Sombrero

plot.Add.Expression('sinc(sqrt(x^2 + y^2))', -15, 15, -15, 15, 120): pico central e anéis que decaem.

<img src="../images/cookbook/expression-sombrero.png" alt="Sombrero">

<sub>[PNG](../images/cookbook/expression-sombrero.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Sombrero`</sub>

```cs
Show(plot, "Sombrero (gota d'água)", new Viridis());
```

<a id="expression-interference"></a>

## Interferência de duas fontes

Soma de dois sincs radiais: cristas construtivas e vales destrutivos entre as fontes.

<img src="../images/cookbook/expression-interference.png" alt="Interferência de duas fontes">

<sub>[PNG](../images/cookbook/expression-interference.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Interference`</sub>

```cs
Show(plot, "Interferência de duas fontes", new Jet(), 40);
```

<a id="expression-spiral"></a>

## Espiral de três braços

atan2(y, x) dá o ângulo em torno da origem; a exponencial apaga os braços nas bordas.

<img src="../images/cookbook/expression-spiral.png" alt="Espiral de três braços">

<sub>[PNG](../images/cookbook/expression-spiral.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Spiral`</sub>

```cs
Show(plot, "Espiral de três braços", new Viridis(), 50);
```

<a id="expression-ackley"></a>

## Função de Ackley

Benchmark de otimização: plano ondulado com um funil profundo no mínimo global (0, 0).

<img src="../images/cookbook/expression-ackley.png" alt="Função de Ackley">

<sub>[PNG](../images/cookbook/expression-ackley.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Ackley`</sub>

```cs
Show(plot, "Ackley", new Jet());
```

<a id="expression-rastrigin"></a>

## Função de Rastrigin

Tigela parabólica coberta por uma grade regular de mínimos locais ('caixa de ovos').

<img src="../images/cookbook/expression-rastrigin.png" alt="Função de Rastrigin">

<sub>[PNG](../images/cookbook/expression-rastrigin.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Rastrigin`</sub>

```cs
Show(plot, "Rastrigin", new Viridis(), 45);
```

<a id="expression-himmelblau"></a>

## Função de Himmelblau

Quatro mínimos locais idênticos; a faixa do colormap limitada destaca os vales.

<img src="../images/cookbook/expression-himmelblau.png" alt="Função de Himmelblau">

<sub>[PNG](../images/cookbook/expression-himmelblau.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Himmelblau`</sub>

```cs
ExpressionSurface3D surface = Show(plot, "Himmelblau", new Viridis(), 35);
surface.ColormapRange = new CoordinateRange(0, 200);
```

<a id="expression-monkey-saddle"></a>

## Sela de macaco

x^3 - 3xy^2: três elevações e três depressões alternadas.

<img src="../images/cookbook/expression-monkey-saddle.png" alt="Sela de macaco">

<sub>[PNG](../images/cookbook/expression-monkey-saddle.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.MonkeySaddle`</sub>

```cs
ExpressionSurface3D surface = Show(plot, "Sela de macaco", new Grayscale());
surface.ShowEdges = true;
surface.EdgeLineStyle.Color = new Color(0, 0, 0, 60);
```

<a id="expression-rose"></a>

## Rosácea polar

cos(5θ)·sin(r)·e^(-0,1r²): cinco pétalas que nascem do centro.

<img src="../images/cookbook/expression-rose.png" alt="Rosácea polar">

<sub>[PNG](../images/cookbook/expression-rose.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Rose`</sub>

```cs
Show(plot, "Rosácea polar", new Jet(), 45);
```

<a id="expression-dunes"></a>

## Dunas (vincos com abs)

abs cria vincos ao longo de x = 0 e y = 0; ondas em losango.

<img src="../images/cookbook/expression-dunes.png" alt="Dunas (vincos com abs)">

<sub>[PNG](../images/cookbook/expression-dunes.png) · fonte: [`Expressions.cs`](../../examples/Plot3D.Examples/Cookbook/Expressions.cs) → `Expressions.Dunes`</sub>

```cs
Show(plot, "Dunas (cristas com abs)", new Viridis(), 40);
```

---

← [CFD e geometria](cfd.md) · [Índice do cookbook](README.md)
