(nav)

# Figuras sem interface (headless)

O núcleo `Plot3D` não depende de Windows Forms, de OpenGL nem de uma janela. Um `Plot` pode ser montado e
exportado num **aplicativo de console**, num **serviço web**, num **job em lote** ou num **teste automatizado**.
É assim que o CI deste repositório gera todas as figuras da documentação: um executável de console numa máquina
sem tela.

| Saída | Pacote necessário | API |
|---|---|---|
| SVG (arquivo ou texto) | só `Plot3D` | `plot.SaveSvg(path, w, h)`, `plot.GetSvgXml(w, h)` |
| PNG / JPEG | `Plot3D.Skia` | `plot.SavePng`, `plot.SaveJpeg`, `plot.GetPngBytes`, `plot.GetImageBytes` |
| PDF (vetorial) | `Plot3D.Skia` | `plot.SavePdf` |
| Qualquer formato | seu `IRenderBackend` | `plot.Render(backend, w, h)` |

Não é preciso referenciar `Plot3D.WinForms` nem o OpenTK.GLControl. O OpenGL só entra em cena quando o plot é
mostrado num `FormsPlot3D`.

Os exemplos abaixo estão em
[`tests/Plot3D.RenderTests/HeadlessExamples.cs`](../tests/Plot3D.RenderTests/HeadlessExamples.cs) e rodam a cada
commit no CI, que confere os arquivos gerados.

## Aplicativo de console: uma figura em três formatos

```csharp
using Plot3D;
using Plot3D.Skia;   // só para PNG/PDF

class Program
{
    static void Main()
    {
        var plot = new Plot();
        var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
        surface.ShowEdges = true;
        plot.Add.Colorbar(surface, "z");
        plot.Axes.ApplyStyle(AxesStyle.Matlab);
        plot.Axes.SetLabels("x", "y", "z");
        plot.Title("peaks(49)");

        plot.SaveSvg("peaks.svg", 1000, 750);   // Plot3D only
        plot.SavePng("peaks.png", 1000, 750);   // Plot3D.Skia
        plot.SavePdf("peaks.pdf", 1000, 750);   // Plot3D.Skia
    }
}
```

<img src="images/headless/peaks.png" width="560">

O tamanho passado na exportação é o tamanho da figura, independente de qualquer janela. Fontes, marcadores e
espessuras de linha são em pixels desse tamanho.

## Quadros para vídeo (turntable)

Mudar a câmera e salvar de novo não refaz a geometria: só a projeção muda.

```csharp
var plot = new Plot();
var torus = plot.Add.ParametricSurface((u, v) => new Coordinates3D(
    (2 + 0.7 * Math.Cos(v)) * Math.Cos(u), (2 + 0.7 * Math.Cos(v)) * Math.Sin(u), 0.7 * Math.Sin(v)),
    0, 2 * Math.PI, 0, 2 * Math.PI, 60, 30);
torus.EdgeLineStyle.Color = new Color(0, 0, 0, 50);
plot.Axes.EqualScale = true;
plot.Axes.FillMode = AxesFillMode.Cube;   // mesmo enquadramento em todos os quadros
plot.AutoZoom();
plot.Camera.Elevation = 30;

for (int frame = 0; frame < 12; frame++)
{
    plot.Camera.Azimuth = 15 + 30 * frame;
    plot.SavePng(string.Format("turntable_{0:00}.png", frame), 480, 360);
}
```

<img src="images/headless/turntable.gif" width="360"> <img src="images/headless/turntable.png" width="760">

Com os quadros, um `ffmpeg -framerate 12 -i turntable_%02d.png turntable.mp4` monta o vídeo.

## Varredura de parâmetros (lote)

Uma figura por caso, com o mesmo limite em Z para comparar:

```csharp
foreach (double k in new[] { 0.5, 1.0, 2.0 })
{
    var plot = new Plot();
    plot.Add.Function((x, y) => Math.Sin(k * x) * Math.Cos(k * y), -3, 3, -3, 3, 60, 60);
    plot.Axes.SetLimitsZ(-1, 1);
    plot.Title(string.Format("sin({0}x)·cos({0}y)", k));
    plot.SavePng(string.Format("sweep_k{0:0.0}.png", k), 480, 360);
}
```

<img src="images/headless/sweep.png" width="760">

## Em memória: serviço web

`GetSvgXml` devolve o SVG como texto; `GetPngBytes` devolve o PNG codificado. Nenhum arquivo é escrito.

```csharp
var plot = new Plot();
plot.Add.Sphere(new Coordinates3D(0, 0, 0), 1, 36, 24);
plot.Axes.EqualScale = true;

string svg = plot.GetSvgXml(600, 450);       // "image/svg+xml"
byte[] png = plot.GetPngBytes(600, 450);     // "image/png"
```

Num controlador ASP.NET (MVC 5, .NET Framework):

```csharp
public ActionResult Surface(double k = 1)
{
    var plot = new Plot();
    plot.Add.Function((x, y) => Math.Sin(k * x) * Math.Cos(k * y), -3, 3, -3, 3, 60, 60);
    return File(plot.GetPngBytes(800, 600), "image/png");
}
```

## Testes automatizados

Sem janela, um teste pode renderizar e inspecionar o resultado: posição em pixels de um ponto de dados
(`plot.TryGetPixel`), hit test (`plot.HitTest`), pan/zoom (`plot.PanBy`, `plot.ZoomAt`) e o próprio SVG.
Os testes deste repositório fazem isso (pan exato, oclusão no hit test, plottables customizados). Para
consultas de pixel sem salvar arquivo, renderize com o backend SVG para atualizar `plot.LastRender`:

```csharp
plot.RenderManager.Backend = new SvgBackend();   // using Plot3D.Rendering.Svg;
plot.Render(800, 600);
Pixel p;
plot.TryGetPixel(new Coordinates3D(0, 1.58, 8.1), out p);
HitTestResult hit = plot.HitTest(p, 6);
```

## Observações

- Exportar não altera a câmera nem `plot.LastRender` (exceto `plot.Render(...)`, que é um render "de verdade").
- O PNG sai com supersampling 2× por padrão (`plot.GetImage(w, h, supersampling)`).
- O SkiaSharp precisa da DLL nativa `libSkiaSharp` (copiada pelo pacote `SkiaSharp.NativeAssets.Win32`); o SVG
  não precisa de nada além do .NET Framework.
- Para muitas figuras grandes, PNG é mais leve que SVG/PDF (vetoriais crescem com o número de triângulos).
