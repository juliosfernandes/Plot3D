[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · **Renderização e exportação** · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Renderização e exportação

Nenhum plottable chama OpenGL: tudo passa por `rp.Graphics` (`IRenderBackend`), o papel do `SKCanvas` no
ScottPlot. Por isso o mesmo código desenha na tela e exporta.

```
IRenderBackend   BeginFrame · Clear · SetViewport · Draw(MeshData, PrimitiveKind, toClip, DrawStyle) · DrawText · DrawTextInFrame · MeasureText
 ├─ OpenGlBackend              tela: cada MeshData vira VAO/VBO, reenviado só quando muda de versão
 └─ SoftwareBackendBase        projeção na CPU + iluminação + algoritmo do pintor → primitivas 2D
     ├─ SvgBackend             LINQ to XML, sem dependências
     └─ SkiaBackend            Plot3D.Skia: PNG/JPEG (raster) e PDF (vetorial)
```

- `MeshData`: posições, cores, normais e índices em unidades de dados, com `Version`.
- `DrawStyle`: cor uniforme ou por vértice, iluminação (`Lit`, `Ambient`), `Opacity`, `DepthMode`
  (`Normal`, `ReadOnly`, `Disabled`), `PushBack` (linhas sobre faces), forma e tamanho de marcador.

## Exportar

```csharp
plot.SaveSvg("grafico.svg", 1200, 900);    // vetorial, sem dependências
plot.SavePng("grafico.png", 1200, 900);    // Plot3D.Skia, supersampling 2× (GetImage(w, h, supersampling))
plot.SaveJpeg("grafico.jpg", 1200, 900, quality: 90);
plot.SavePdf("grafico.pdf", 1200, 900);    // vetorial
plot.Render(new MeuBackend(), 800, 600);   // qualquer IRenderBackend
```

Exportar não altera `plot.LastRender` (usado pela interação na tela) nem a câmera.

| Formato | Pontos fortes | Cuidados |
|---|---|---|
| SVG | vetorial, sem dependências, abre em navegadores e no Inkscape | arquivos crescem com o número de triângulos (cada triângulo suave vira gradientes) |
| PNG/JPEG | rápido, tamanho previsível, bom para muitas malhas | raster |
| PDF | vetorial para artigos/relatórios | como no SVG, o tamanho cresce com a malha; o poppler (visualizadores Linux) desbota gradientes translúcidos |

## Cores suaves por vértice

Cada vértice tem sua cor (colormap + iluminação). OpenGL interpola na GPU; o Skia raster usa `DrawVertices`;
SVG e PDF não têm triângulo com três cores, então cada triângulo vira gradientes lineares (exatos quando a cor
varia numa direção só; senão o triângulo é subdividido).

<table><tr>
<td><img src="images/tests/smooth-vertex-colors.png" width="380"><br><sub>um triângulo RGB e uma malha suave</sub></td>
<td><img src="images/cookbook/surfaces-colormap.png" width="380"><br><sub>colormap</sub></td>
</tr></table>

## Antialiasing

| | OpenGL | SVG / Skia |
|---|---|---|
| Faces e linhas | MSAA (`new FormsPlot3D(samples)`, padrão 8) | antialiasing do motor 2D; costuras entre triângulos opacos escondidas (`HideSeams`) |
| Faces translúcidas | MSAA | sem AA por triângulo (bordas compartilhadas cobrem cada pixel uma vez, sem costuras); o PNG sai em 2× e é reduzido |
| Marcadores | SDF no shader com borda suavizada | formas vetoriais |
| Texto | texturas com cobertura | texto nativo |

## Transparência

- Plottables opacos primeiro; depois os transparentes, sem escrever profundidade.
- Os triângulos de cada malha transparente são reordenados de trás para frente a cada quadro (OpenGL: só o
  índice é reenviado). Nos backends de software, o algoritmo do pintor ordena a cena inteira.
- Com opacidade constante, a cor de cada pixel depende só de quantas camadas há nele; as regiões mais escuras
  são sobreposições, como no MATLAB.

<table><tr>
<td><img src="images/cookbook/surfaces-transparency.png" width="380"></td>
<td><img src="images/cookbook/cfd-transparent-layers.png" width="380"></td>
</tr></table>

## Iluminação

Difusa com luz ambiente, nos dois lados das faces, calculada por pixel no OpenGL e por vértice em SVG/Skia/PDF.
A luz (`plot.Lighting`) acompanha a câmera por padrão, 30° à direita e acima (como o `camlight right` do
MATLAB), ou fica fixa na cena; `Ambient` e `IsLit` são ajustados por superfície. Detalhes e exemplos em
[Iluminação](lighting.md).

## Marcadores

Como no ScottPlot, tamanho e espessura dos marcadores são **em pixels de tela**: não mudam com zoom ou rotação.
Formas: `FilledCircle`, `OpenCircle`, `FilledSquare`, `OpenSquare`, `FilledDiamond`, `OpenDiamond`,
`FilledTriangleUp`, `OpenTriangleUp`, `Cross`, `Eks`. Superfícies também podem ter marcadores nos nós.

<img src="images/cookbook/scatter-marker-shapes.png" width="480">

## Textos

Três tipos (ver [Plottables](plottables.md#textos)): em pixels (`Annotation`), presos a pontos (`Text3D`) e
deitados em planos 3D (`PlaneText3D`, que gira com a cena e pode ser ocultado por superfícies).

<img src="images/tests/text-kinds.png" width="480">

## Desempenho

- Geometria em unidades de dados, montada só quando os dados mudam (`Invalidate()`); pan/rotação/zoom só mudam
  uma matriz.
- Grade e textos em cache; render sob demanda.
- Hit test em O(n) por plottable (a projeção dos vértices para oclusão fica em cache até a câmera mudar).

## Limitações conhecidas

- OpenGL core: linhas com largura > 1 px dependem do driver; point sprites somem quando o centro sai da tela.
- SVG/Skia: sem z-buffer, o algoritmo do pintor pode errar triângulos que se interpenetram.
- Vértices vão para a GPU como `float` em coordenadas de dados: dados com offset grande (1e6 ± 1) perdem precisão.
- Só os eixos padrão desenham painéis; eixos secundários funcionam para transformação e autoscale.
- Ainda não há controle WPF nativo (use `WindowsFormsHost`).
