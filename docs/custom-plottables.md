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

## 8. Exemplo: vórtice de Biot–Savart, setas em pixels ou na escala do modelo

O `Quiver3D` do exemplo tem dois modos de tamanho (`SizeMode`):

| Modo | Comprimento da seta | Com zoom |
|---|---|---|
| `ArrowSizeMode.Data` | $\lvert\mathbf{u}\rvert \times$ `Scale`, em unidades do gráfico | cresce junto com o modelo |
| `ArrowSizeMode.Pixels` | `ArrowLengthPx` pixels (opcional: $\times \lvert\mathbf{u}\rvert/\lvert\mathbf{u}\rvert_{max}$ com `PixelLengthByMagnitude`) | igual em qualquer zoom; a cor mostra $\lvert\mathbf{u}\rvert$ |

<table><tr>
<td><img src="images/cookbook/custom-biot-savart-pixels.png" width="380"><br><sub>setas em pixels</sub></td>
<td><img src="images/cookbook/custom-biot-savart-data.png" width="380"><br><sub>setas na escala do modelo</sub></td>
</tr></table>

**O campo.** A velocidade induzida por um filamento de vórtice de circulação $\Gamma$ vem da lei de Biot–Savart:

$$\mathbf{u}(\mathbf{x}) = \frac{\Gamma}{4\pi} \int_C \frac{d\mathbf{l}' \times (\mathbf{x} - \mathbf{x}')}{\lvert \mathbf{x} - \mathbf{x}' \rvert^{3}}$$

Para um filamento reto e infinito ao longo de $z$, a integral dá um escoamento circular no plano $xy$:

$$u_\theta = \frac{\Gamma}{2\pi r}, \qquad \mathbf{u} = \frac{\Gamma}{2\pi r^{2}}\,(-y,\; x,\; 0), \qquad r = \sqrt{x^2 + y^2}$$

**Raio mínimo.** O campo é singular em $r = 0$ ($\lvert\mathbf{u}\rvert \to \infty$). Os exemplos não desenham setas com
$r < r_{min}$ (o círculo vermelho), o que também limita a maior velocidade desenhada a
$\lvert\mathbf{u}\rvert_{max} = \Gamma / (2\pi r_{min})$; com $\Gamma = 1$ e $r_{min} = 0{,}3$, cerca de $0{,}53$. Outra opção, comum em
CFD, é regularizar o núcleo (vórtice de Rankine ou de Lamb–Oseen) em vez de cortar.

```csharp
for (double x = -2; x <= 2; x += 0.25)
    for (double y = -2; y <= 2; y += 0.25)
    {
        double r2 = x * x + y * y;
        if (r2 < rMin * rMin) continue;                 // sem setas dentro do raio mínimo
        double k = gamma / (2 * Math.PI * r2);          // u = Γ/(2π r²) (−y, x, 0)
        origins.Add(new Coordinates3D(x, y, 0));
        vectors.Add(new Coordinates3D(-k * y, k * x, 0));
    }
var quiver = plot.Add.Plottable(new Quiver3D(origins.ToArray(), vectors.ToArray()));
quiver.SizeMode = ArrowSizeMode.Pixels;    // ou Data, com quiver.Scale = 0.6
quiver.ArrowLengthPx = 18;
```

**Como o modo em pixels funciona.** A geometria continua em unidades do gráfico, mas é refeita a cada quadro, porque
depende da câmera. No `Render`, cada origem $\mathbf{o}$ e um ponto a um passo curto $\delta$ na direção
$\hat{\mathbf{u}}$ são projetados na tela com `rp.Scene.Project(Axes.DataToClip, ...)`. Isso dá quantos pixels uma unidade
mede naquela direção, e daí o comprimento em unidades do gráfico:

$$s = \frac{\lVert P(\mathbf{o} + \delta\,\hat{\mathbf{u}}) - P(\mathbf{o}) \rVert}{\delta} \;\;[\text{px por unidade}], \qquad L_{dados} = \frac{L_{px}}{s}$$

Setas apontadas para a câmera ($s \approx 0$) são puladas. No modo `Data`, a geometria é montada uma vez só e
reaproveitada até os dados mudarem (`Invalidate`).

## 9. Exemplo: bolhas 5D (`Bubble3D`)

Cinco dimensões por amostra: posição $(x, y, z)$, **cor** (um valor no colormap, com colorbar) e **tamanho** (outro
valor). Cada amostra vira uma esfera iluminada (icosfera com 320 faces), todas numa malha só.

<img src="images/cookbook/custom-bubbles.png" width="520">

```csharp
var bubbles = plot.Add.Plottable(new Bubble3D(centers, temperature, population) { Colormap = new Jet() });
plot.Add.Colorbar(bubbles, "Temperatura [°C]");
```

- **Raio em fração da caixa, não em unidades dos dados.** Num gráfico de bolhas, $x$, $y$ e $z$ costumam ter unidades
  diferentes (km e m, no exemplo): uma esfera em unidades dos dados viraria um elipsoide. A cada quadro, a esfera
  unitária é escalada pelo inverso da escala de cada eixo (`Axes.DataScale`), e as normais pela escala direta, então
  ela sai redonda na tela qualquer que seja a faixa dos eixos.
- **Tamanho.** O valor é levado linearmente para `[MinRadius, MaxRadius]`. Com `VolumeProportional` (padrão), o
  **volume** é que fica proporcional ao valor ($r \propto \sqrt[3]{v}$), a leitura natural de uma esfera; sem ele,
  o raio.
- Hit test, hover, seleção e legenda vêm da classe base, como no `Quiver3D`.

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
