**Início** · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Documentação do Plot3D

Plot3D é uma biblioteca C# de gráficos 3D interativos sobre **OpenTK (OpenGL)**, com as abstrações do
**ScottPlot 5**: `Plot`, `plot.Add.*`, `IPlottable3D`, eixos que não são plottables, render actions,
`RenderPack`, `UserInputProcessor`. Os mesmos plottables desenham na tela (OpenGL), em **SVG** e, com o
pacote Skia, em **PNG, JPEG e PDF**.

<table>
<tr>
<td><a href="cookbook/axes.md#axes-matlab-style"><img src="images/cookbook/axes-matlab-style.png" width="270"></a></td>
<td><a href="cookbook/parametric.md#parametric-teacup"><img src="images/cookbook/parametric-teacup.png" width="270"></a></td>
<td><a href="cookbook/cfd.md#cfd-wing-pressure"><img src="images/cookbook/cfd-wing-pressure.png" width="270"></a></td>
</tr>
<tr>
<td><a href="cookbook/custom.md#custom-vortex-quiver"><img src="images/cookbook/custom-vortex-quiver.png" width="270"></a></td>
<td><a href="cookbook/scatter.md#scatter-lorenz"><img src="images/cookbook/scatter-lorenz.png" width="270"></a></td>
<td><a href="cookbook/trisurface.md#trisurface-scattered-measurements"><img src="images/cookbook/trisurface-scattered-measurements.png" width="270"></a></td>
</tr>
</table>

## Por onde começar

| Página | Conteúdo |
|---|---|
| [Primeiros passos](getting-started.md) | Requisitos, projetos da solução, o controle WinForms, o primeiro gráfico, salvar arquivos |
| [Figuras sem interface](headless.md) | Console, lote, quadros de vídeo, serviço web e testes: SVG/PNG/PDF sem Windows Forms nem OpenGL |
| [Cookbook](cookbook/README.md) | Receitas com código e figura (superfícies, paramétricas, malhas, pontos, eixos, câmera, textos, legenda, CFD) |
| [Arquitetura](architecture.md) | Correspondência com o ScottPlot 5, pipeline de render actions, `RenderPack`, câmera, coordenadas, cache de geometria |
| [Plottables](plottables.md) | Catálogo dos plottables prontos e de suas propriedades |
| [Eixos](axes.md) | Estilos MATLAB/matplotlib, ticks, grades, box, limites, autoscale, escala igual, preencher a janela, colorbar, legenda |
| [Iluminação](lighting.md) | Luz presa à câmera ou fixa na cena, luz ambiente, superfícies sem luz, modelo de sombreado por backend |
| [Interação](interaction.md) | Mouse e teclado, pan e zoom exatos, hit test com oclusão, seleção, hover, respostas customizadas |
| [Renderização e exportação](rendering.md) | Backends (OpenGL, SVG, Skia), PNG/PDF, antialiasing, transparência, marcadores, textos, desempenho |
| [Plottables customizados](custom-plottables.md) | Passo a passo para criar um plottable (exemplo completo: `Quiver3D`) |
| [Roadmap](roadmap.md) | Plano para separar o OpenGL e levar o Plot3D a Linux, macOS, WPF, Avalonia, navegador e celular |
| [CFD e geometria](cfd.md) | Escala preservada, sem eixos, cor por campo escalar, transparência, exportação |

## Exemplo mínimo

```csharp
var formsPlot = new FormsPlot3D { Dock = DockStyle.Fill };   // controle WinForms (OpenGL)
Controls.Add(formsPlot);

Plot plot = formsPlot.Plot;
var surface = plot.Add.Function((x, y) => Math.Sin(x) * Math.Cos(y), -3, 3, -3, 3);
plot.Add.Colorbar(surface, "z");
plot.Axes.ApplyStyle(AxesStyle.Matlab);
plot.Axes.SetLabels("x", "y", "z");
plot.Title("sin(x)·cos(y)");

plot.SaveSvg("grafico.svg", 1000, 750);     // sem dependências
plot.SavePng("grafico.png", 1000, 750);     // Plot3D.Skia
```

## Como a documentação é gerada

As figuras do cookbook não são capturas feitas à mão: cada receita é um método C# em
[`examples/Plot3D.Examples/Cookbook`](../examples/Plot3D.Examples/Cookbook), os testes de render
(`tests/Plot3D.RenderTests`) executam todas a cada commit no CI e `tools/make_docs.py` copia o código de
cada método para a página, ao lado da figura. O demo mostra as mesmas receitas no menu **Exemplos**.
