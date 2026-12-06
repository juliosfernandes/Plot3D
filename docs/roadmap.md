[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · **Roadmap**

# Roadmap: OpenGL separado e outras plataformas

Objetivo: o mesmo núcleo do Plot3D rodando em Windows (WinForms, WPF sem host), Linux e macOS (Avalonia),
navegador (Blazor WebAssembly), celular (MAUI) e servidores, **sem perder a compatibilidade com o
Visual Studio 2017 Express** para o núcleo e o desktop Windows.

## Ponto de partida (levantamento do código)

| Acoplamento | Onde | Tamanho |
|---|---|---|
| OpenGL de fato | `src/Plot3D/Rendering/OpenGL` (backend, shaders, malhas na GPU, texto em texturas) + `RenderManager` (backend padrão) | 5 arquivos, ~850 linhas |
| OpenTK como matemática | 33 arquivos do núcleo; na API pública: `Vector3` (37×), `Matrix4` (22×), `Vector4` (12×), `Vector3d` (7×), `Vector2` (1×) | espalhado |
| System.Drawing | `TextMeasurer`, `Color` (conversões), `GlLabelRenderer` (texturas de texto) | 3 arquivos |
| Janela e entrada | `Plot3D.WinForms/FormsPlot3D.cs` | 190 linhas |

Todo o resto — plottables, eixos, render actions, interação (`UserInputProcessor`), hit test, SVG, Skia —
já fala só com `IRenderBackend` e não depende de plataforma.

## Arquitetura alvo

```
Plot3D            netstandard2.0 (+ net461)  núcleo + SVG, sem dependências de plataforma
Plot3D.Skia       netstandard2.0 (+ net461)  PNG/JPEG/PDF + desenho interativo por software
Plot3D.OpenGL     netstandard2.0 (+ net461)  backend GPU independente de janela (GL 3.3 core / GLES 3 / WebGL2)
Plot3D.WinForms   net461                     GLControl (OpenTK 3.3.3, só para o contexto) → Plot3D.OpenGL
Plot3D.WPF        net461 + net8-windows      GLWpfControl (GPU) ou SKElement (Skia), sem WindowsFormsHost
Plot3D.Avalonia   net8                       OpenGlControlBase (GPU) ou desenho Skia
Plot3D.Blazor     net8 (WASM)                SKGLView → Skia; depois backend WebGL2
Plot3D.Maui       net8                       SKCanvasView + gestos de toque
```

Princípio: o núcleo só conhece `IRenderBackend`. Cada controle cria um contexto (GL ou Skia), escolhe o
backend e encaminha mouse ou toque ao `UserInputProcessor`.

## Restrição: Visual Studio 2017 Express

O Express 2017 abre projetos C# para .NET Framework no formato antigo de `.csproj` com `packages.config`
(o formato atual, gerado por `tools/gen_csproj.py`) e aceita pacotes NuGet `netstandard2.0` em projetos
net461. Ele não instala o .NET Core SDK, então não abre projetos SDK-style multi-target nem .NET 8. Por isso:

1. **Dois arquivos de projeto para os mesmos fontes** em `Plot3D`, `Plot3D.Skia` e `Plot3D.OpenGL`:
   - `X.csproj` — formato antigo, net461, para o VS2017 Express (gerado por `tools/gen_csproj.py`);
   - `X.Standard.csproj` — SDK-style, netstandard2.0, compilado pelo CI (`dotnet build`) e usado pelas
     plataformas novas e pelos pacotes NuGet.

   Os dois compilam os mesmos `.cs` da pasta, então não divergem.
2. **C# 7.3 fixo** (`LangVersion`) no núcleo, no Skia e no OpenGL.
3. **OpenGL sem dependência externa**: um carregador próprio das poucas dezenas de funções GL usadas
   (ponteiro de função do contexto → delegate). Funciona igual em net461 e netstandard2.0; o contexto vem do
   host (GLControl, GLWpfControl, Avalonia, GLFW, EGL).
4. **Duas soluções**:
   - `Plot3D.sln` (VS2017 Express): núcleo, Skia, OpenGL, WinForms, Examples, demo e testes — tudo net461;
   - `Plot3D.All.sln` (`dotnet` CLI / CI): além dessas, Avalonia, WPF net8, Blazor e MAUI.

## Fases

Tamanhos: P (pequeno), M (médio), G (grande).

### Fase 0 — Decisões e protótipos (P)

- **Linha de base de imagens**: guardar as figuras atuais do cookbook e dos testes como referência e criar a
  comparação pixel a pixel com tolerância (`tools/compare_images.py` + passo no CI). Todas as fases seguintes
  são validadas contra ela.
- **Protótipos de viabilidade**:
  1. carregador GL próprio obtendo as funções a partir do contexto do GLControl (net461), desenhando um
     triângulo e uma malha com o shader atual;
  2. StbTrueTypeSharp (C# puro, netstandard2.0) gerando um atlas de fonte;
  3. projeto `Plot3D.Standard.csproj` SDK-style compilando os fontes atuais pelo `dotnet build` no CI.
- **Fonte embutida**: Liberation Sans (SIL OFL 1.1, mesmas larguras do Arial) para o texto sair igual em todos
  os backends. Feito para o núcleo: tabela de larguras gerada por `tools/gen_text_metrics.py`.

### Fase 1 — Núcleo neutro (G, quebra a API)

1. **Matemática**: OpenTK → `System.Numerics` (`Vector3`, `Vector4`, `Matrix4x4`, pacote
   `System.Numerics.Vectors` no net461). A convenção é a mesma do OpenTK 3 (vetor-linha, `v * M`), o que reduz
   o risco. `Vector3d` → `Coordinates3D` (já existe). `LookAt` e projeções → `Matrix4x4.CreateLookAt` etc., com
   testes unitários comparando com as matrizes atuais.
2. **Texto sem System.Drawing** *(feito)*: interface `ITextMeasurer`; o núcleo mede com a tabela da
   Liberation Sans (`BuiltInTextMeasurer`) e o SVG declara `Arial, Liberation Sans, …`; o Skia mede com a própria
   fonte; o OpenGL usa `GdiTextMeasurer` (System.Drawing), que vai junto com ele para `Plot3D.OpenGL`. As conversões
   `Color` ↔ `System.Drawing.Color` vão para o pacote WinForms.
3. **OpenGL fora do núcleo**: `Rendering/OpenGL` → projeto `Plot3D.OpenGL`. O `RenderManager.Backend` deixa
   de ter o GL como padrão; o controle injeta o backend *(feito: o `FormsPlot3D` cria o `OpenGlBackend`)*.
4. **Alvos**: net461 (formato antigo) e netstandard2.0 (SDK-style), C# 7.3.

**Pronto quando**: o núcleo compila sem OpenTK e sem System.Drawing; os testes numéricos passam; as imagens
ficam dentro da tolerância da linha de base.

### Fase 2 — `Plot3D.OpenGL` portátil (G)

- `new OpenGlBackend(getProcAddress, perfil)`: independente de janela.
- Shaders em duas variantes: GLSL 330 core e 300 es (serve ao WebGL2).
- **Linhas grossas e marcadores como quads na GPU**: `glLineWidth` > 1 não existe no macOS (core profile) nem
  em GLES/WebGL; também resolve marcadores que somem quando o centro sai da tela.
- **Texto por atlas de fonte** no lugar das texturas do System.Drawing (feito com um atlas SDF pré-gerado:
  sem dependência nova, nem StbTrueType).
- WinForms adaptado: o GLControl só cria o contexto.
- **CI testando o OpenGL** pela primeira vez: Linux com Mesa (llvmpipe) sob `xvfb-run`, renderizando as
  receitas e comparando com o backend de software.

### Fase 3 — Linux e .NET 8 sem interface (M)

- Testes compilados também para `net8.0` (SDK-style) e CI em matriz Windows + Ubuntu.
- SkiaSharp no Linux (`SkiaSharp.NativeAssets.Linux`) e fonte instalada no runner.
- Exemplo de servidor: ASP.NET Core minimal API devolvendo SVG/PNG, com Dockerfile, publicável no Render ou
  no Cloud Run.

### Fase 4 — Avalonia (M)

- `AvaPlot3D`: caminho GPU com `OpenGlControlBase` + `Plot3D.OpenGL`; Skia como alternativa automática.
- Demo Avalonia com o menu de receitas (Windows, Linux, macOS).

### Fase 5 — WPF nativo (P–M)

- net8: `GLWpfControl` (OpenGL num `D3DImage`), sem `WindowsFormsHost`.
- net461: `SKElement` (Skia) — este abre no VS2017 Express.

### Fase 6 — Blazor WebAssembly (M)

- Componente `<Plot3DView>` sobre `SKGLView` com `SkiaBackend` e eventos de ponteiro.
- Desempenho do desenho por software durante a interação: sem alocações por quadro, ordenação por chave
  numérica, qualidade reduzida enquanto arrasta (sem arestas, malha simplificada) e total ao soltar.
- Site de demonstração no GitHub Pages: o cookbook interativo no navegador.

### Fase 7 — Opcionais (G)

- Backend WebGL2 para Blazor (interop JS ou bindings GL do WASM), reaproveitando os shaders 300 es.
- MAUI: ações de toque no `UserInputProcessor` (pinça = zoom, dois dedos = pan, toque = seleção) +
  `SKCanvasView`.

## Riscos

| Risco | Mitigação |
|---|---|
| Erros sutis na troca de matemática (ordem de multiplicação, mão da câmera) | linha de base de imagens + testes de matriz |
| Medidas de texto diferentes mudam o layout | fonte embutida igual em todos os backends; tolerância nas comparações |
| VS2017 Express não abre SDK-style nem .NET 8 | dois `.csproj` por biblioteca (antigo + SDK-style) e duas soluções; C# 7.3 |
| Desenho por software lento em malhas grandes (Blazor/MAUI) | qualidade reduzida durante a interação; backend WebGL2 depois |
| Tamanho do SkiaSharp no WASM (alguns MB) | carregamento sob demanda; WebGL2 elimina a dependência |
| Quebra da API (tipos de vetor) | projeto ainda 0.x; nota de migração (mesmos nomes de campo `X`, `Y`, `Z`) |

## Progresso

| Passo | Estado |
|---|---|
| Fase 0 — comparação de figuras com a linha de base (`tools/compare_images.py`, no CI) | feito |
| Fase 0 — `Plot3D.Standard.csproj` (SDK-style, netstandard2.0) compilando os mesmos fontes | feito; agora bloqueia o CI |
| Fase 0 — fonte embutida (Liberation Sans) e medição de texto sem System.Drawing | feito |
| Fase 1 — `RenderManager` sem OpenGL padrão (o `FormsPlot3D` injeta o backend) | feito |
| Fase 1 — projeto `Plot3D.OpenGL` separado (formato antigo, abre no VS2017 Express) | feito |
| Fase 1 — matemática OpenTK → System.Numerics; núcleo sem OpenTK | feito — figuras idênticas (diferença 0 em 54) |
| Fase 2 — bindings GL próprios (`Gl.cs`, ~55 funções); `Plot3D.OpenGL` sem OpenTK; GLControl só cria o contexto | feito |
| Fase 2 — OpenGL testado no CI: job Linux (Mono + OSMesa/llvmpipe) renderiza as 54 receitas e compara com referência própria | feito |
| Fase 2 — linhas grossas e marcadores como quads na GPU (vertex shader, pontas redondas, duas passadas) | feito |
| Fase 2 — atlas de fonte SDF (Liberation Sans, gerado por script e embutido) no lugar do System.Drawing; `Plot3D.OpenGL` sem System.Drawing | feito |
| Fase 2 — perfil OpenGL ES 3.0 / WebGL2 (`GlProfile.Es30`): shaders GLSL 300 es validados (glslangValidator) e renderizados no CI, idênticos ao desktop | feito |
| Fase 2 — `Plot3D.OpenGL.Standard.csproj` (netstandard2.0, mesmos fontes; bloqueia o CI) | feito |
| Fase 3 — projetos netstandard2.0 (Skia, exemplos) e net8.0 (testes de render e de OpenGL); job `linux-net8` no CI | feito — figuras Linux × Windows diferem até 1,9% (fonte) |
| Fase 3 — `Plot3D.WebDemo` (ASP.NET Core minimal API, SVG/PNG/PDF) com Dockerfile, testado no CI (build, run, requisições) | feito |
| Fase 3 — publicar o demo (Render ou Cloud Run) | depende de uma conta do usuário |
| Fase 4 — `AvaPlot3D` (Avalonia 11): OpenGL com framebuffer MSAA próprio, perfil ES escolhido pelo contexto, Skia como alternativa automática | feito — testado headless (Skia) e o caminho GL com OSMesa; falta rodar numa máquina com tela |
| Fase 4 — demo Avalonia com o menu de receitas | feito (compila no CI) |
| Fase 5 — WPF nativo | pulada por decisão do usuário (o WinForms segue disponível via `WindowsFormsHost`) |
| Fase 6 — `<Plot3DView>` (Blazor WebAssembly, SkiaSharp WebGL/CPU), demo com o cookbook, smoke test no Chromium headless | feito |
| Fase 6 — desempenho: AOT, chamadas agrupadas ao Skia, qualidade reduzida no arraste | feito — falta medir numa máquina com GPU |
| Fase 6 — site no GitHub Pages | branch `gh-pages` publicado pelo CI; ativar o Pages depende do usuário (repositório privado exige plano pago) |
| Software (SVG/Skia/PDF) — interseções: divisão nos cruzamentos (BVH) + ordem por relação frente/trás (Newell) | feito |
| OpenGL — alfa do framebuffer acumula cobertura (`BlendFuncSeparate`): leitura de pixels com cores iguais às do Skia | feito |

Fase 1 concluída: o núcleo (`Plot3D`) não depende mais de OpenTK, System.Drawing nem OpenGL, e compila como
net461 (VS2017 Express) e netstandard2.0. As projeções em `MathUtil` copiam as fórmulas do OpenTK (profundidade
em [−1, 1]); por isso as 54 figuras de referência saíram idênticas. O OpenTK fica restrito a `Plot3D.OpenGL`
(chamadas GL) e `Plot3D.WinForms` (contexto do GLControl).

Resultado do protótipo SDK-style: fora a pasta `Rendering/OpenGL`, só o `RenderManager` (backend padrão) e o
`TextMeasurer` (System.Drawing) impediam o núcleo de compilar em netstandard2.0; os dois foram resolvidos. A
matemática do OpenTK 3.3.3 compila referenciando a DLL net20, e sai na Fase 1.

## Ordem

0 (P) → 1 (G) → 2 (G) → 3 (M) → 4 (M) → 5 (P–M) → 6 (M) → 7 (G)

As fases 1 e 2 são a fundação. Depois delas, cada plataforma é um controle fino (200–400 linhas), porque
entrada e desenho já são independentes de plataforma.

## Decisões tomadas

- A API pode quebrar na Fase 1 (versão 0.x).
- O VS2017 Express continua suportado para núcleo, Skia, OpenGL, WinForms, demo e testes (net461).
- OpenGL com carregador próprio, sem Silk.NET nem OpenTK 4 no backend; OpenTK 3.3.3 só cria o contexto no
  WinForms.
- Bibliotecas com dois arquivos de projeto (antigo para o Express, SDK-style para o CI e as plataformas novas).
