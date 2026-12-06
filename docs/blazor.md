[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · **Navegador (Blazor)** · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# No navegador (Blazor WebAssembly)

`Plot3D.Blazor` traz o componente `<Plot3DView>`: o mesmo `Plot` e as mesmas interações do WinForms e do
Avalonia (botão esquerdo gira, botão do meio faz pan, roda dá zoom), rodando em .NET dentro do navegador. A cena
é montada em C# (o mesmo pipeline do SVG/PDF, com os cruzamentos resolvidos) e pintada pelo SkiaSharp.

```razor
<Plot3DView Plot="@plot" Style="width:100%;height:600px" />

@code {
    Plot plot = new Plot();
    protected override void OnInitialized()
    {
        plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 49, 49);
        plot.Axes.ApplyStyle(AxesStyle.Matlab);
    }
}
```

<img src="images/blazor/blazor-demo.png" width="640">

*O demo (`demo/Plot3D.Blazor.Demo`) aberto no Chromium headless do CI.*

## Parâmetros

| Parâmetro | Padrão | Efeito |
|---|---|---|
| `Plot` | — | o gráfico; trocar por outro descarta o anterior |
| `Style` | `width:100%;height:500px` | CSS do contêiner |
| `UseGpu` | `true` | pinta com Skia sobre WebGL; `false`: rasterizador de CPU do Skia |
| `FastWhileDragging` | `true` | durante o arraste: sem divisão de cruzamentos e sem antialiasing; qualidade total ao soltar |
| `SmoothShadingWhileDragging` | `true` | mantém o gradiente (cores por vértice) durante o arraste; custa quase o mesmo que a cor lisa |
| `OnFrame` | — | recebe o tempo de cada quadro (ms); `LastRenderMilliseconds` e `LastPaintMilliseconds` separam cena e pintura |

## Desempenho

O que foi feito para o navegador:

- **AOT** (`RunAOTCompilation`): o C# é compilado para WebAssembly em vez de interpretado (cerca de 1,5× nesta
  cena; o download do site vai de 18 para 33 MB).
- **Chamadas agrupadas ao Skia**: triângulos consecutivos numa única `DrawVertices` e linhas de mesma cor numa
  única `DrawPoints`. Eram milhares de chamadas por quadro, caras no WebAssembly; de quebra, a malha fica sem
  frestas entre triângulos.
- **Qualidade reduzida durante o arraste** (`FastWhileDragging`).

Tempos medidos no CI (Chromium headless numa VM, sem GPU real: o WebGL ali é emulado em software), arrastando:
peaks 49×49 com arestas ≈ 40 ms, camadas transparentes ≈ 27 ms, bule ≈ 73 ms, Lorenz ≈ 40–65 ms. Numa
máquina comum, com GPU, os tempos devem ser bem menores; o demo mostra os números ao vivo e tem a opção GPU/CPU
(também por URL: `?cpu`).

## Publicar

O site é estático (`dotnet publish` gera `wwwroot`). Para compilar: `dotnet workload install wasm-tools`
(com um SDK mais novo que o .NET 8: `wasm-tools-net8`). O CI publica e testa o demo a cada push e envia o
resultado para o branch `gh-pages`, pronto para o GitHub Pages, com endereço `/Plot3D/`. Em repositório privado,
o GitHub Pages exige plano pago; o mesmo conteúdo serve em qualquer hospedagem estática (Cloudflare Pages,
Netlify), apontada para o branch `gh-pages`.
