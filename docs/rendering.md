[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · **Renderização e exportação** · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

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

## Cruzamentos entre superfícies (SVG, Skia, PDF)

Sem z-buffer, os backends de software pintam de trás para frente. Ordenar pelo centro de cada triângulo erra
onde duas superfícies se cruzam (aparece uma "escada" no corte). Por isso, com `ResolveIntersections = true`
(padrão), o pipeline de software faz como o OpenGL:

1. **Divide os triângulos nas interseções.** Uma BVH por malha acha os pares que se cruzam (teste de Möller);
   cada triângulo cortado vira pedaços que ficam inteiramente de um lado. Isso independe da câmera e fica em
   cache até a malha mudar.
2. **Ordena por relação real de frente e trás** (ideia de Newell). Uma grade na tela encontra os pares que se
   sobrepõem e cuja ordem por profundidade pode estar errada; um teste de plano decide quem está atrás, e uma
   ordenação topológica aplica essas relações (linhas inclusive). O resto segue a ordem por profundidade.

Só cenas com mais de uma superfície pagam o custo. Medidas (Mono, duas superfícies que se cruzam, 800×600):

| Malha | Sem | Com, 1º quadro | Com, quadros seguintes |
|---|---|---|---|
| 2 × 40×40 | 8 ms | 67 ms | 28 ms |
| 2 × 200×200 | 210 ms | 700 ms | 370 ms |
| 2 × 500×500 | 1,4 s | 3,8 s | 1,9 s |

A interação na janela usa OpenGL, então esse custo só aparece ao exportar.

```csharp
var svg = new SvgBackend { ResolveIntersections = false };   // ordem antiga (mais rápida)
plot.Render(svg, 800, 600);
Console.WriteLine(svg.LastIntersectionStats);                 // pares, cortes, tempos
```

## Iluminação

Difusa com luz ambiente, nos dois lados das faces, calculada por pixel no OpenGL e por vértice em SVG/Skia/PDF.
A luz (`plot.Lighting`) acompanha a câmera por padrão, 30° à direita e acima (como o `camlight right` do
MATLAB), ou fica fixa na cena; `Ambient` e `IsLit` são ajustados por superfície. Detalhes e exemplos em
[Iluminação](lighting.md).

## Linhas e marcadores no OpenGL

Linhas e marcadores viram quads na tela, montados no vertex shader (sem `glLineWidth`, sem point sprites e sem
geometry shader, o que também serve a GLES/WebGL2): qualquer largura em pixels, pontas arredondadas como no
SVG/Skia, bordas suavizadas pela distância ao segmento, e marcadores recortados por pixel em vez de sumirem
quando o centro sai da tela. O desenho é em duas passadas (miolo gravando profundidade, depois a borda), para
a borda de um segmento não esconder o vizinho. `OpenGlBackend.ScreenSpaceStrokes = false` volta ao modo antigo.

## Marcadores

Como no ScottPlot, tamanho e espessura dos marcadores são **em pixels de tela**: não mudam com zoom ou rotação.
Formas: `FilledCircle`, `OpenCircle`, `FilledSquare`, `OpenSquare`, `FilledDiamond`, `OpenDiamond`,
`FilledTriangleUp`, `OpenTriangleUp`, `Cross`, `Eks`. Superfícies também podem ter marcadores nos nós.

<img src="images/cookbook/scatter-marker-shapes.png" width="480">

## Textos

Três tipos (ver [Plottables](plottables.md#textos)): em pixels (`Annotation`), presos a pontos (`Text3D`) e
deitados em planos 3D (`PlaneText3D`, que gira com a cena e pode ser ocultado por superfícies).

No OpenGL, o texto vem de um atlas de campo de distância (SDF) da Liberation Sans embutido no
`Plot3D.OpenGL` (135 KB, gerado por `tools/gen_font_atlas.py`): uma textura serve a qualquer tamanho, rotação e
perspectiva, sem System.Drawing nem fonte instalada. O layout usa as mesmas métricas do SVG/Skia, então caixas
e alinhamentos coincidem. `Embolden` (padrão 0,25 px) engrossa um pouco o contorno para o texto pequeno ter o
peso de um rasterizador com hinting.

<img src="images/tests/text-kinds.png" width="480">

## Desempenho

- Geometria em unidades de dados, montada só quando os dados mudam (`Invalidate()`); pan/rotação/zoom só mudam
  uma matriz.
- Grade e textos em cache; render sob demanda.
- Hit test em O(n) por plottable (a projeção dos vértices para oclusão fica em cache até a câmera mudar).

## Limitações conhecidas

- SVG/Skia: cruzamentos entre superfícies diferentes são resolvidos; uma superfície que corta a si mesma não é
  dividida (a ordem por profundidade ainda pode errar nesse caso).
- Vértices vão para a GPU como `float` em coordenadas de dados: dados com offset grande (1e6 ± 1) perdem precisão.
- Só os eixos padrão desenham painéis; eixos secundários funcionam para transformação e autoscale.
- Ainda não há controle WPF nativo (use `WindowsFormsHost`).
