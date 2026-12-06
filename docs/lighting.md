[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · **Iluminação** · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · [CFD](cfd.md) · [Roadmap](roadmap.md)

# Iluminação

As superfícies (`Surface3D`, `ParametricSurface3D`, `TriSurface3D`) são iluminadas por **uma luz direcional**
compartilhada, `plot.Lighting`. Linhas, marcadores, textos, eixos e a colorbar não são iluminados.

<table><tr>
<td><img src="images/cookbook/lighting-default.png" width="380"><br><sub>luz padrão (camlight right)</sub></td>
<td><img src="images/cookbook/lighting-headlight.png" width="380"><br><sub>farol (headlight)</sub></td>
</tr></table>

## Modelo

Para cada ponto da superfície, com normal **n** e direção da luz **L**:

```
cor final = cor × (Ambient + (1 − Ambient) · |n · L|)
```

- **Difusa (Lambert)** nas **duas faces**: o valor absoluto faz o lado de trás de uma superfície aberta
  (uma folha, uma faixa de Möbius) receber luz como o da frente.
- **Ambient** (por superfície, padrão 0.35): a fração de luz que não depende da orientação. 0 deixa as faces de
  lado pretas; 1 elimina o sombreado.
- Não há reflexo especular nem atenuação: as cores do colormap ficam reconhecíveis (veja
  [impactos de adicionar reflexo](#reflexo-especular)).
- A alfa (transparência) não é afetada pela luz.

| Backend | Onde a luz é calculada |
|---|---|
| OpenGL | por pixel (fragment shader), com as normais interpoladas |
| SVG / Skia / PDF | por vértice (Gouraud) e interpolada no triângulo; com malhas grossas, o sombreado fica mais facetado |

As normais são calculadas pelos plottables a partir da malha, em cada nó, e levadas ao
espaço da caixa dos eixos com `Axes.NormalScale`, então ficam corretas com escalas diferentes em X, Y e Z.

## Luz presa à câmera (padrão)

```csharp
plot.Lighting.Mode = LightMode.CameraRelative;   // padrão
plot.Lighting.AzimuthOffset = 30;                // graus à direita da direção de visão
plot.Lighting.ElevationOffset = 30;              // graus acima
```

É o `camlight right` do MATLAB: a luz vem de cima e um pouco da direita de quem olha, e acompanha a câmera.
Ao girar, as faces voltadas para você continuam bem iluminadas. Com `0` e `0` a luz vem exatamente da
câmera (farol): tudo que está de frente fica claro, e o relevo aparece menos. Ângulos grandes (luz rasante)
realçam detalhes de superfícies quase planas.

<img src="images/cookbook/lighting-grazing.png" width="480">

## Luz fixa na cena

```csharp
plot.Lighting.SetFixed(azimuthDeg: 0, elevationDeg: 20);   // luz vindo de +x, 20° acima do plano XY
// ou: plot.Lighting.Mode = LightMode.Fixed; plot.Lighting.Direction = new Vector3(1, 0, 0.36f);
```

A luz fica parada em relação aos dados (como o `light('Position', ...)` do MATLAB): ao girar a câmera, o lado
iluminado continua o mesmo e o sombreado na tela muda. `Direction` é dado nas coordenadas da caixa dos eixos.

<img src="images/cookbook/lighting-fixed-in-scene.png" width="480">

## Luz ambiente e superfícies sem luz

```csharp
surface.Ambient = 0.1f;    // sombras fortes
surface.Ambient = 0.8f;    // quase sem sombreado
surface.IsLit = false;     // sem iluminação: as cores são exatamente as do colormap
```

<table><tr>
<td><img src="images/cookbook/lighting-ambient.png" width="380"><br><sub>Ambient 0.1 e 0.8</sub></td>
<td><img src="images/cookbook/lighting-colormap-lit-vs-unlit.png" width="380"><br><sub>colormap com e sem luz</sub></td>
</tr></table>

A iluminação escurece as faces inclinadas, então uma cor na tela pode não corresponder ao mesmo valor na
colorbar. Para ler valores (mapas de pressão, temperatura), use `IsLit = false` ou um `Ambient` alto; para
perceber a forma, deixe a luz ligada.

<img src="images/cookbook/lighting-unlit.png" width="480">

## Plottables customizados

Para iluminar a geometria de um plottable seu, forneça normais no `MeshData` e passe a luz da cena no
`DrawStyle`:

```csharp
mesh.Set(positions, colors, normals, indices);
rp.Graphics.Draw(mesh, PrimitiveKind.Triangles, Axes.DataToClip, new DrawStyle
{
    Lit = true,
    NormalScale = Axes.NormalScale,             // normais de dados → caixa dos eixos
    LightDirection = Axes.Scene.LightDirection, // vem de plot.Lighting
    Ambient = 0.35f,
});
```

## Reflexo especular

Ainda não existe. Os impactos de adicioná-lo:

- Exigiria luz fixa na cena para o brilho "andar" ao girar.
- Seria barato no OpenGL (por pixel), mas grosseiro em SVG/Skia (por vértice).
- Arquivos SVG/PDF maiores (mais variação de cor por triângulo).
- Puxa as cores para o branco, o que atrapalha a leitura contra a colorbar. Por isso faria sentido deixá-lo
  desligado por padrão e ligá-lo por material.

Receitas: [Iluminação](cookbook/lighting.md).
