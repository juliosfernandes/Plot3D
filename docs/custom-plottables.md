[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · **Plottables customizados** · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Plottables customizados

Um plottable é qualquer classe que implementa `IPlottable3D`. O jeito recomendado é herdar de
`Plottable3DBase`, que já cuida de visibilidade, eixos, texto da legenda, cache de geometria, seleção e hover.
O exemplo completo deste guia é o [`Quiver3D`](../examples/Plot3D.Examples/Quiver3D.cs): setas 3D coloridas
pela magnitude, com hit test, hover, seleção e colorbar.

<img src="images/cookbook/custom-vortex-quiver.png" width="560">

## 1. O contrato mínimo

```csharp
public class Quiver3D : Plottable3DBase
{
    public override AxisLimits3D GetAxisLimits() { ... }   // usado pelo autoscale
    protected override void BuildGeometry() { ... }        // monta MeshData, só quando os dados mudam
    public override void Render(RenderPack rp) { ... }     // desenha a cada quadro
    protected override Coordinates3D GetElementCoordinates(int index) { ... } // para seleção/hover
}
```

## 2. Limites dos dados

```csharp
public override AxisLimits3D GetAxisLimits()
{
    var limits = AxisLimits3D.NoLimits;
    for (int i = 0; i < origins.Length; i++)
    {
        Coordinates3D o = origins[i], v = vectors[i];
        limits = limits.Expand(o.X, o.Y, o.Z);
        limits = limits.Expand(o.X + v.X * Scale, o.Y + v.Y * Scale, o.Z + v.Z * Scale);
    }
    return limits;
}
```

Plottables sem dados no espaço (como a colorbar) devolvem `AxisLimits3D.NoLimits` e não interferem no autoscale.

## 3. Geometria em cache

`BuildGeometry()` preenche um `MeshData` **em unidades de dados**. Ele só roda depois de `Invalidate()`; girar,
dar zoom ou mudar os limites dos eixos não refaz nada (só muda a matriz `Axes.DataToClip`).

```csharp
private readonly MeshData arrows = new MeshData();

protected override void BuildGeometry()
{
    var positions = new List<float>();   // x, y, z por vértice
    var colors = new List<float>();      // r, g, b, a por vértice (0–1)
    // ... dois vértices por segmento: haste e duas linhas da ponta, cor pelo colormap ...
    arrows.Set(positions.ToArray(), colors.ToArray());
}

public void SetData(Coordinates3D[] origins, Coordinates3D[] vectors)
{
    this.origins = origins;
    this.vectors = vectors;
    Invalidate();   // a geometria é refeita uma vez, no início do próximo quadro
}
```

`MeshData.Set(positions, colors, normals, indices)`: cores, normais (para iluminação) e índices são opcionais.

## 4. Desenhar

```csharp
public override void Render(RenderPack rp)
{
    Prepare(rp);   // não faz nada se os dados não mudaram
    rp.Graphics.Draw(arrows, PrimitiveKind.Lines, Axes.DataToClip, new DrawStyle { LineWidth = LineWidth });
    RenderInteractionOverlays(rp);   // anel de hover + marcadores de seleção (da classe base)
}
```

`PrimitiveKind`: `Points` (marcadores em pixels, com `PointShape`/`PointSize`), `Lines`, `LineStrip`,
`Triangles` (com `Lit = true` e normais para iluminação). O mesmo `Draw` funciona em OpenGL, SVG, Skia e PDF.

Opções úteis do `DrawStyle`:

| Campo | Uso |
|---|---|
| `Color` | cor uniforme (sem ela, usa as cores por vértice) |
| `Lit`, `NormalScale`, `LightDirection`, `Ambient` | iluminação: `NormalScale = Axes.NormalScale`, `LightDirection = Axes.Scene.LightDirection` |
| `Opacity` + `Depth = DepthMode.ReadOnly` | transparência (implemente também `ITransparent`) |
| `PushBack` | faces um pouco atrás, para linhas na mesma superfície aparecerem por cima |
| `Depth = DepthMode.Disabled` | desenhar por cima de tudo (overlays) |

## 5. Interação (opcional)

```csharp
public class Quiver3D : Plottable3DBase, IHitTestable, ISelectable, IHasColorAxis
{
    public HitTestResult HitTest(Pixel pixel, float tolerancePx)
    {
        return HitTestElements(pixel, tolerancePx, origins.Length);   // usa GetElementCoordinates(i)
    }

    protected override Coordinates3D GetElementCoordinates(int index) { return origins[index]; }
}
```

- `HitTestElements` projeta os elementos, respeita a tolerância e ignora os escondidos por superfícies opacas.
- `ISelectable` já é implementado por `Plottable3DBase` (`Select`, `ClearSelection`, `IsSelected`).
- Hover: `quiver.IsHighlightEnabled = true` usa o anel padrão; sobrescreva `RenderElementHighlight` ou
  `RenderPlottableHighlight` para outro destaque. O `HitTestResult.Tag` pode carregar o que você precisar.

## 6. Colorbar, legenda e outras capacidades

| Interface | Para quê |
|---|---|
| `IHasColorAxis` (`Colormap`, `GetColorRange()`) | ser fonte de `plot.Add.Colorbar(...)` |
| `CreateLegendItem()` (override) / `LegendText` | item de legenda com linha, marcador ou preenchimento |
| `ITransparent` | entrar na fila de transparentes (desenhados depois, de trás para frente) |
| `IOccluder` | esconder elementos atrás de você no hit test (superfícies opacas) |
| `IRenderLast` | desenhar depois de tudo (overlays em pixels, como colorbar e anotações) |
| `IReservesPlotArea` | reservar margem em pixels (a caixa dos eixos encolhe) |
| `IManagesAxisLimits` | ajustar limites dos eixos a cada quadro (ex.: janela deslizante) |
| `IGpuResource` | liberar caches de backend (já em `Plottable3DBase`) |

## 7. Usar

```csharp
var quiver = plot.Add.Plottable(new Quiver3D(origins, vectors) { Scale = 0.35 });
quiver.LegendText = "Velocidade";
quiver.IsHighlightEnabled = true;
plot.Add.Colorbar(quiver, "|u|");
```

A receita completa está no [cookbook](cookbook/custom.md); o teste de render confirma que o `Quiver3D`
participa do hit test como os plottables prontos.

## Sem a classe base

Para algo muito simples, implemente `IPlottable3D` diretamente:

```csharp
public class Marker3D : IPlottable3D
{
    private readonly MeshData mesh = new MeshData();
    public Coordinates3D Location { get; set; }
    public bool IsVisible { get; set; } = true;
    public IAxes3D Axes { get; set; } = new Axes3D();
    public IEnumerable<LegendItem> LegendItems { get { return Enumerable.Empty<LegendItem>(); } }
    public AxisLimits3D GetAxisLimits() { return AxisLimits3D.NoLimits.Expand(Location.X, Location.Y, Location.Z); }

    public void Render(RenderPack rp)
    {
        mesh.Set(new[] { (float)Location.X, (float)Location.Y, (float)Location.Z });
        rp.Graphics.Draw(mesh, PrimitiveKind.Points, Axes.DataToClip,
            new DrawStyle { Color = Colors.Red, PointSize = 14, PointShape = MarkerShape.FilledDiamond });
    }
}
```
