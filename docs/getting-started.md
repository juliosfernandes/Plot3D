[Início](README.md) · **Primeiros passos** · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Primeiros passos

## Requisitos

| Item | Versão |
|---|---|
| Linguagem | C# 7.3 |
| Framework | .NET Framework 4.6.1 |
| IDE | Visual Studio 2017 (15.8+) ou mais novo, com o *targeting pack* do 4.6.1 |
| OpenGL | 3.3 (core profile) |
| Pacotes (NuGet, `packages.config`) | núcleo: nenhum; `Plot3D.OpenGL`/`Plot3D.WinForms`: OpenTK 3.3.3, OpenTK.GLControl 3.3.3; `Plot3D.Skia`: SkiaSharp 2.88.9 |

No 4.6.1 o SkiaSharp usa o assembly `lib\netstandard2.0` (o pacote não tem build para 4.6.1). Num executável
seu, deixe `<AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>` para resolver as versões de
`System.Memory` e afins.

## Projetos da solução

```
Plot3D.sln
├─ src/Plot3D               núcleo: Plot, plottables, eixos, render actions, SVG (net461 e netstandard2.0, sem dependências)
├─ src/Plot3D.OpenGL        backend OpenGL (GPU)
├─ src/Plot3D.WinForms      FormsPlot3D (GLControl) + encaminhamento de mouse/teclado
├─ src/Plot3D.Skia          SkiaBackend + plot.SavePng / SaveJpeg / SavePdf
├─ examples/Plot3D.Examples receitas do cookbook e o plottable de exemplo Quiver3D
├─ demo/Plot3D.Demo         aplicativo WinForms com todas as receitas no menu Exemplos
├─ tests/Plot3D.RenderTests testes de render (geram as figuras desta documentação)
└─ tools/                   gen_csproj.py (projetos VS2017), make_docs.py (páginas do cookbook)
```

`Plot3D` não depende de UI, OpenGL, OpenTK nem do Skia: dá para gerar SVG num serviço ou num teste sem janela.
A matemática usa `System.Numerics` (`Vector3`, `Vector4`, `Matrix4x4`) e `Plot3D.Vector3d` (double).

## O controle WinForms

```csharp
using Plot3D;
using Plot3D.WinForms;

public class MainForm : Form
{
    private readonly FormsPlot3D formsPlot = new FormsPlot3D { Dock = DockStyle.Fill };

    public MainForm()
    {
        Controls.Add(formsPlot);
        Plot plot = formsPlot.Plot;

        var surface = plot.Add.Function((x, y) => Math.Exp(-(x * x + y * y)), -2, 2, -2, 2, 50, 50);
        surface.ShowEdges = true;
        plot.Axes.SetLabels("x", "y", "z");
    }
}
```

- `new FormsPlot3D(8)` escolhe as amostras de MSAA (padrão 8).
- `formsPlot.Reset(novoPlot)` troca o plot inteiro (o antigo libera seus recursos de GPU).
- Depois de mudar dados de um plottable, chame `Invalidate()` nele e `formsPlot.Refresh()`.

<img src="images/cookbook/quickstart-surface-from-function.png" width="480">

## Adicionando dados

Tudo começa em `plot.Add`, como no ScottPlot:

```csharp
plot.Add.Function(f, xMin, xMax, yMin, yMax, nx, ny);   // Surface3D de z = f(x, y)
plot.Add.Surface(xs, ys, zs);                           // Surface3D de uma grade (vetores X, Y + matriz Z)
plot.Add.ParametricSurface((u, v) => ..., u0, u1, v0, v1, nu, nv); // superfícies que dobram/fecham
plot.Add.Sphere(centro, raio);
plot.Add.TriSurface(xs, ys, zs);                        // pontos irregulares → Delaunay
plot.Add.Scatter(xs, ys, zs);                           // linha + marcadores
plot.Add.ScatterLine(xs, ys, zs) / ScatterPoints(...)
plot.Add.Colorbar(fonte, "título");
plot.Add.Annotation("texto", Alignment.UpperLeft);      // texto em pixels
plot.Add.Text("rótulo", x, y, z);                       // texto preso a um ponto 3D
plot.Add.PlaneText("texto", origem, right, up, altura); // texto deitado num plano
plot.Add.Plottable(meuPlottable);                       // qualquer IPlottable3D
```

Veja o [catálogo de plottables](plottables.md) e o [cookbook](cookbook/README.md).

## Salvando arquivos

```csharp
plot.SaveSvg("grafico.svg", 1200, 900);   // Plot3D (sem dependências)
plot.SavePng("grafico.png", 1200, 900);   // Plot3D.Skia (supersampling 2× por padrão)
plot.SaveJpeg("grafico.jpg", 1200, 900);
plot.SavePdf("grafico.pdf", 1200, 900);   // vetorial
string svg = plot.GetSvgXml(800, 600);
```

Exportar não mexe na câmera nem no estado da tela. Nada disso precisa de janela: veja
[Figuras sem interface](headless.md) (console, lote, serviço web, testes) e
[Renderização e exportação](rendering.md).

## Mouse e teclado (padrão)

| Entrada | Ação |
|---|---|
| Arrastar com o botão esquerdo | girar |
| Arrastar com o botão do meio (ou Shift + esquerdo) | pan 1:1 (o ponto agarrado fica sob o cursor) |
| Roda | zoom mantendo fixo o ponto sob o cursor |
| Arrastar com o botão direito | zoom em torno do ponto clicado |
| Duplo clique / **A** | autoscale + autozoom |
| **F** · **R** · **0–3** · **P** | autozoom · reset · vistas (iso, XY, XZ, YZ) · ortográfica/perspectiva |
| Clique (Ctrl = adicionar) · **Esc** | selecionar · limpar seleção |

Mais em [Interação](interaction.md).

## Rodando o demo e os testes

- Abra `Plot3D.sln`, defina `Plot3D.Demo` como projeto de inicialização e rode. O menu **Exemplos** tem todas as
  receitas; **Exportar** salva SVG, PNG ou PDF do que está na tela.
- `tests\Plot3D.RenderTests\bin\Release\Plot3D.RenderTests.exe render-output` gera as figuras e roda as
  verificações numéricas (hit test, pan/zoom exatos, oclusão...). Depois,
  `python tools/make_docs.py render-output` atualiza as páginas do cookbook.
- Se adicionar arquivos `.cs`, `python tools/gen_csproj.py` regenera os `.csproj` (formato VS2017).
