[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · **Avalonia** · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Avalonia (Windows, Linux, macOS)

`Plot3D.Avalonia` traz o `AvaPlot3D`, o equivalente Avalonia do `FormsPlot3D`: as mesmas interações (botão
esquerdo gira, botão do meio faz pan 1:1, roda dá zoom no ponto do cursor) e a mesma API (`Plot`, `Reset`,
`Refresh`). É um projeto SDK-style (Avalonia 11, netstandard2.0); no VS2017 Express continue com o WinForms.

```csharp
var plot = new AvaPlot3D();
plot.Plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
plot.Plot.Axes.ApplyStyle(AxesStyle.Matlab);
window.Content = plot;
```

<img src="images/avalonia/avaplot-headless.png" width="560">

*Quadro capturado no CI pelo teste headless (Linux, sem tela).*

## Como desenha

| `Rendering` | O que acontece |
|---|---|
| `Auto` (padrão) | OpenGL se a plataforma oferecer; Skia se não houver OpenGL ou se algo falhar |
| `OpenGL` | só OpenGL |
| `Skia` | só Skia (pintor por software); também é o modo dos testes headless |

- **OpenGL**: o `GlPlotView` (sobre o `OpenGlControlBase` do Avalonia) desenha com o `OpenGlBackend` num
  framebuffer próprio, com profundidade e **antialiasing MSAA 4×** (`GlFramebuffer`), e copia o resultado para o
  framebuffer do Avalonia. No Windows o Avalonia costuma entregar OpenGL ES 3.0 (ANGLE), e o perfil `Es30` é
  escolhido sozinho pela versão do contexto; no Linux e no macOS, OpenGL desktop.
- **Skia**: o `SkiaPlotView` monta as primitivas na thread da interface e as pinta na thread de render do
  Avalonia, com um backend por quadro.
- `ActiveRenderer` diz o que está desenhando (ex.: `OpenGL ES: OpenGL ES 3.0.0 (ANGLE ...)` ou `Skia`), e
  `LastFallbackReason` diz por que caiu para o Skia, se caiu.

Os pixels são físicos (tamanho lógico × escala da tela), como no WinForms.

## Demo e testes

- `demo/Plot3D.Avalonia.Demo`: o cookbook numa janela, com o renderer ativo na barra de status
  (`dotnet run --project demo/Plot3D.Avalonia.Demo`).
- `tests/Plot3D.AvaloniaTests`: Avalonia headless no CI; renderiza um quadro, confere o conteúdo e simula um
  arraste do mouse que precisa girar a câmera.
- O caminho OpenGL do controle (framebuffer MSAA + cópia) é testado no CI com OSMesa, nos dois perfis.
