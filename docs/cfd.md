[Início](README.md) · [Primeiros passos](getting-started.md) · [Sem interface](headless.md) · [Cookbook](cookbook/README.md) · [Arquitetura](architecture.md) · [Plottables](plottables.md) · [Eixos](axes.md) · [Iluminação](lighting.md) · [Interação](interaction.md) · [Avalonia](avalonia.md) · [Navegador (Blazor)](blazor.md) · [Renderização e exportação](rendering.md) · [Plottables customizados](custom-plottables.md) · **CFD** · [Roadmap](roadmap.md)

# CFD e geometria

Para visualizar geometrias e campos (malhas de painéis, asas, corpos), normalmente se quer a escala real
preservada, sem eixos e com cor por um campo escalar.

<table><tr>
<td><img src="images/cookbook/cfd-wing-pressure.png" width="380"></td>
<td><img src="images/cookbook/cfd-panel-body.png" width="380"></td>
</tr></table>

## Configuração recomendada

```csharp
plot.Axes.Frameless();                     // sem eixos e grades, margens mínimas
plot.Axes.EqualScale = true;               // 1 unidade = mesmo comprimento em X, Y e Z
plot.Axes.FillMode = AxesFillMode.Cube;    // enquadramento fixo ao girar
plot.AutoZoom();
```

- **`Cube` + `EqualScale`**: o enquadramento é calculado uma vez pelo `AutoZoom` e não muda ao girar.
- **`StretchToFill` + `EqualScale`**: ocupa o máximo da janela sem distorcer, mas o tamanho varia um pouco ao
  girar (a projeção da geometria muda), como no MATLAB.

Nos dois casos uma esfera continua redonda.

## Cor por campo escalar

`ParametricSurface3D.ColorValues` recebe um valor por nó (Cp, pressão, temperatura, vorticidade...) e o
colormap mapeia esses valores. A colorbar usa a mesma faixa.

```csharp
var wing = plot.Add.ParametricSurface(xs, ys, zs);   // grade (corda × envergadura)
wing.ColorValues = cp;                               // double[nu, nv]
wing.Colormap = new Jet();
plot.Add.Colorbar(wing, "Cp");
```

Para malhas não estruturadas (triângulos), use `TriSurface3D` com índices e `VertexColors`. Para campos
vetoriais, o [`Quiver3D`](custom-plottables.md) do exemplo é um ponto de partida.

## Malha de painéis

Arestas visíveis (`ShowEdges`, `EdgeLineStyle`) mostram a discretização; o hit test devolve o quad sob o mouse
com índices `(i, j)` em `QuadHitInfo`, útil para inspecionar valores de um painel:

```csharp
plot.HoverChanged += (s, e) =>
{
    var quad = e.Current?.Tag as QuadHitInfo;
    if (quad != null) status.Text = $"painel ({quad.I}, {quad.J}): Cp = {cp[quad.I, quad.J]:0.000}";
};
```

## Transparência e camadas

Superfícies translúcidas (isosuperfícies, esteiras, domínios) com `Opacity < 1` são ordenadas por
profundidade a cada quadro; vértices atrás de superfícies **opacas** não são escolhidos pelo hit test.

<img src="images/cookbook/cfd-transparent-layers.png" width="480">

## Exportação para relatórios

- PNG para figuras com malhas grandes (tamanho previsível).
- PDF/SVG para figuras vetoriais; com malhas muito finas, os arquivos crescem (cada triângulo com gradiente vira
  objetos no arquivo).

Receitas: [CFD e geometria](cookbook/cfd.md).
