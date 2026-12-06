[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · **Interação** · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Interação

Como no ScottPlot 5, o controle só encaminha eventos: um `UserInputProcessor` transforma-os em ações
(`IUserAction`) e passa por uma lista de respostas (`IUserActionResponse`), que você pode editar.

## Padrões

| Entrada | Resposta | Ação |
|---|---|---|
| Arrastar com o botão esquerdo | `MouseDragRotate` | girar (azimute/elevação) |
| Arrastar com o botão do meio, ou Shift + esquerdo | `MouseDragPan` | pan 1:1 |
| Roda | `MouseWheelZoom` | zoom mantendo fixo o ponto sob o cursor |
| Arrastar com o botão direito | `MouseDragZoom` | zoom em torno do ponto clicado |
| Duplo clique, **A** | `DoubleClickAutoScale`, `KeyboardAutoscale` | autoscale + autozoom |
| **F** | `KeyboardAutoZoom` | reenquadrar a câmera |
| **R** / Home, **0–3**, **P** | | reset, vistas (iso, XY, XZ, YZ), ortográfica ↔ perspectiva |
| Clique (Ctrl = adicionar), **Esc** | `SingleClickSelect` | seleção |
| Mover o mouse | `MouseMoveHover` | hover |

```csharp
var responses = formsPlot.UserInputProcessor.UserActionResponses;
responses.RemoveAll(r => r is MouseDragZoom);                          // tirar uma resposta
responses.Add(new MouseDragRotate(StandardMouseButtons.Right));        // ou mapear outro botão
formsPlot.UserInputProcessor.RestoreDefaults();
```

## Pan e zoom exatos

`plot.PanBy(dx, dy)` e `plot.ZoomAt(pixel, fator)` usam a mesma projeção do render, inclusive o
stretch-to-fill. O pan resolve a relação 2×2 entre um passo da câmera (direita/cima) e o deslocamento em pixels,
então o ponto agarrado fica sob o cursor; o zoom aplica o fator e faz o pan que devolve o ponto sob o cursor ao
mesmo pixel. Nos testes, o erro fica abaixo de 0,0001 px (projeção ortográfica).

## Hit test

```csharp
HitTestResult hit = plot.HitTest(pixel, tolerancePx: 8);
// hit.Plottable, hit.Index, hit.Kind (Point/Vertex/Face), hit.Coordinates, hit.DistancePx, hit.Depth, hit.Tag
```

- Cada `IHitTestable` devolve o seu melhor candidato; o `Plot` escolhe o mais próximo em pixels e, empatando,
  o mais próximo da câmera.
- `Tag` é livre para o plottable guardar o que precisar no render (a `ParametricSurface3D` guarda `QuadHitInfo`
  com índices e pesos baricêntricos).
- **Oclusão**: superfícies opacas (`IOccluder`) escondem o que está atrás. Um vértice atrás de uma face — da mesma
  superfície ou de outra — não é escolhido; ganha o vértice visível mais próximo. Superfícies transparentes não
  escondem nada. Desligue com `plot.HitTestOcclusion = false`.

Hit test numa esfera, marcando só o quadrilátero mais próximo da câmera:

<img src="images/tests/sphere-hit-test.png" width="480">

## Seleção

`plot.SelectAt(pixel, additive)` (ou o clique) chama `ISelectable.Select(hit, additive)` no plottable atingido
e dispara `plot.SelectionChanged`. Os plottables prontos desenham os elementos selecionados por cima.

## Hover

Não existe interface de destaque: o estado fica no `Plot`, e cada plottable decide o que fazer.

1. `MouseMoveHover` chama `plot.HoverAt(pixel)` a cada movimento; o resultado fica em `plot.CurrentHover`, e só
   há redesenho quando o elemento sob o cursor muda.
2. `plot.HoverChanged` avisa a aplicação (tooltip, barra de status...).
3. No `Render`, o plottable consulta `rp.Plot.CurrentHover`. Os prontos usam `IsHighlightEnabled`,
   `HighlightTarget` (`Element` ou `Plottable`) e `HighlightColor`.

```csharp
sphere.IsHighlightEnabled = true;                     // contorna o quad sob o mouse
helix.IsHighlightEnabled = true;
helix.HighlightTarget = HighlightTarget.Plottable;    // destaca a linha inteira
var hover = formsPlot.UserInputProcessor.UserActionResponses.OfType<MouseMoveHover>().First();
hover.Filter = p => p is ParametricSurface3D;         // só algumas plottables participam
plot.HoverChanged += (s, e) => status.Text = e.Current?.ToString() ?? "";
```

<table><tr>
<td><img src="images/tests/hover-sphere-face.png" width="380"><br><sub>hover de face</sub></td>
<td><img src="images/tests/hover-scatter-whole.png" width="380"><br><sub>hover do objeto inteiro</sub></td>
</tr></table>
