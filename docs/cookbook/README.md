[Home](../README.md) · [Getting started](../getting-started.md) · **Cookbook** · [Plottables](../plottables.md) · [Colors](../colors.md) · [Axes](../axes.md) · [Lighting](../lighting.md) · [Interaction](../interaction.md) · [Headless](../headless.md) · [Avalonia](../avalonia.md) · [Blazor](../blazor.md) · [Rendering & export](../rendering.md) · [Custom plottables](../custom-plottables.md) · [CFD](../cfd.md) · [Architecture](../architecture.md)

# Cookbook

93 recipes in 17 categories. Every figure is rendered by the exact code shown on its page: the render tests run every recipe on each commit and `tools/make_docs.py` builds these pages, so code and pictures never drift apart. Try them live in the [web demo](https://juliosfernandes.github.io/Plot3D/).

- [Quickstart](quickstart.md) — The simplest plots: a surface, a line, a point cloud, and several things together.
- [Surfaces z = f(x, y)](surfaces.md) — Surface3D: a regular grid in X and Y, with a colormap or a solid color, edges, markers, transparency and holes.
- [Parametric surfaces](parametric.md) — ParametricSurface3D: a (u, v) grid mapped to (x, y, z) that can fold and close. Spheres, tori, surfaces of revolution, and real-world objects.
- [Triangle meshes](trisurface.md) — TriSurface3D: scattered points triangulated by Delaunay, or explicit triangles.
- [Points and lines](scatter.md) — Scatter3D: screen-pixel markers (ScottPlot shapes), lines, and colormap colors.
- [Points: grid, Delaunay or line](auto.md) — AutoPlot3D takes plain (x, y, z) points and decides how to draw them: a grid surface, a Delaunay surface or a line. Kind says which, Reason says why.
- [Axes, ticks and grids](axes.md) — MATLAB and matplotlib styles, tick direction and length, minor ticks, major and minor grids, box, limits, equal scale, and hidden axes.
- [Camera and views](camera.md) — Preset views, octants, orthographic (default) or perspective projection, fill the window or a cubic box.
- [Lighting](lighting.md) — One directional light (plot.Lighting) attached to the camera or fixed in the scene, per-surface ambient light, and unlit surfaces.
- [Text](text.md) — A title, annotations in screen coordinates, labels pinned to 3D points, and text lying on planes.
- [Legend and colorbar](legend-colorbar.md) — A legend of the plottables that have a LegendText; a MATLAB-style colorbar for any IHasColorAxis.
- [Colormaps and palettes](colors.md) — The 32 colormaps and 25 palettes of ScottPlot 5, reversed and custom colormaps, and choosing the colors new plottables get.
- [Custom plottables](custom.md) — How to create a new plottable by deriving from Plottable3DBase. The full Quiver3D source is in src/tests/Plot3D.Examples/Quiver3D.cs.
- [Mouse and keyboard](interaction.md) — The default mouse bindings are only a starting list: remap buttons, add selection, lock rotation, or write your own responses, such as dragging data. Each recipe shows the code to run on your control's UserInputProcessor; try them in the demos.
- [CFD and geometry](cfd.md) — Geometry with preserved scale (EqualScale + Cube), without axes, colored by a scalar field.
- [Moving and rotating](transform.md) — Transform places a plottable on the axes without touching its data: rotation, translation, scale and a pivot. Only a matrix changes, so large meshes can be moved every frame; parents make parts move with a body.
- [Typed functions](expression.md) — ExpressionSurface3D: z = f(x, y) written as text ('sinc(sqrt(x^2 + y^2))') and compiled by AlgebraicParser; the expression, domain and resolution stay editable.

## [Quickstart](quickstart.md)

<table>
<tr><td align="center" valign="top"><a href="quickstart.md#quickstart-surface-from-function"><img src="../images/cookbook/quickstart-surface-from-function.png" width="250" alt="Surface from a function"><br><sub>Surface from a function</sub></a></td><td align="center" valign="top"><a href="quickstart.md#quickstart-line"><img src="../images/cookbook/quickstart-line.png" width="250" alt="3D line"><br><sub>3D line</sub></a></td><td align="center" valign="top"><a href="quickstart.md#quickstart-point-cloud"><img src="../images/cookbook/quickstart-point-cloud.png" width="250" alt="Point cloud"><br><sub>Point cloud</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="quickstart.md#quickstart-combined"><img src="../images/cookbook/quickstart-combined.png" width="250" alt="Several plottables, labels and a legend"><br><sub>Several plottables, labels and a legend</sub></a></td></tr>
</table>

## [Surfaces z = f(x, y)](surfaces.md)

<table>
<tr><td align="center" valign="top"><a href="surfaces.md#surfaces-colormap"><img src="../images/cookbook/surfaces-colormap.png" width="250" alt="Colormap"><br><sub>Colormap</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-jet-with-edges"><img src="../images/cookbook/surfaces-jet-with-edges.png" width="250" alt="Jet with edges"><br><sub>Jet with edges</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-solid-color"><img src="../images/cookbook/surfaces-solid-color.png" width="250" alt="Solid color"><br><sub>Solid color</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="surfaces.md#surfaces-explicit-grid"><img src="../images/cookbook/surfaces-explicit-grid.png" width="250" alt="Explicit grid"><br><sub>Explicit grid</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-markers"><img src="../images/cookbook/surfaces-markers.png" width="250" alt="Markers on the nodes"><br><sub>Markers on the nodes</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-transparency"><img src="../images/cookbook/surfaces-transparency.png" width="250" alt="Transparency"><br><sub>Transparency</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="surfaces.md#surfaces-colormap-range"><img src="../images/cookbook/surfaces-colormap-range.png" width="250" alt="Fixed colormap range"><br><sub>Fixed colormap range</sub></a></td><td align="center" valign="top"><a href="surfaces.md#surfaces-holes"><img src="../images/cookbook/surfaces-holes.png" width="250" alt="Holes with NaN"><br><sub>Holes with NaN</sub></a></td></tr>
</table>

## [Parametric surfaces](parametric.md)

<table>
<tr><td align="center" valign="top"><a href="parametric.md#parametric-sphere"><img src="../images/cookbook/parametric-sphere.png" width="250" alt="Sphere"><br><sub>Sphere</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-torus"><img src="../images/cookbook/parametric-torus.png" width="250" alt="Torus"><br><sub>Torus</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-mobius"><img src="../images/cookbook/parametric-mobius.png" width="250" alt="Möbius strip"><br><sub>Möbius strip</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="parametric.md#parametric-color-values"><img src="../images/cookbook/parametric-color-values.png" width="250" alt="Color by a scalar"><br><sub>Color by a scalar</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-teapot"><img src="../images/cookbook/parametric-teapot.png" width="250" alt="Utah teapot"><br><sub>Utah teapot</sub></a></td><td align="center" valign="top"><a href="parametric.md#parametric-vase"><img src="../images/cookbook/parametric-vase.png" width="250" alt="Vase (surface of revolution with Shapes.Revolve)"><br><sub>Vase (surface of revolution with Shapes.Revolve)</sub></a></td></tr>
</table>

## [Triangle meshes](trisurface.md)

<table>
<tr><td align="center" valign="top"><a href="trisurface.md#trisurface-scattered-measurements"><img src="../images/cookbook/trisurface-scattered-measurements.png" width="250" alt="Scattered measurements + Delaunay"><br><sub>Scattered measurements + Delaunay</sub></a></td><td align="center" valign="top"><a href="trisurface.md#trisurface-explicit-triangles"><img src="../images/cookbook/trisurface-explicit-triangles.png" width="250" alt="Explicit triangles"><br><sub>Explicit triangles</sub></a></td></tr>
</table>

## [Points and lines](scatter.md)

<table>
<tr><td align="center" valign="top"><a href="scatter.md#scatter-marker-shapes"><img src="../images/cookbook/scatter-marker-shapes.png" width="250" alt="Marker shapes"><br><sub>Marker shapes</sub></a></td><td align="center" valign="top"><a href="scatter.md#scatter-lorenz"><img src="../images/cookbook/scatter-lorenz.png" width="250" alt="Line colored by time: the Lorenz attractor"><br><sub>Line colored by time: the Lorenz attractor</sub></a></td><td align="center" valign="top"><a href="scatter.md#scatter-two-clusters"><img src="../images/cookbook/scatter-two-clusters.png" width="250" alt="Two clouds with a legend"><br><sub>Two clouds with a legend</sub></a></td></tr>
</table>

## [Points: grid, Delaunay or line](auto.md)

<table>
<tr><td align="center" valign="top"><a href="auto.md#auto-grid"><img src="../images/cookbook/auto-grid.png" width="250" alt="Points that form a grid"><br><sub>Points that form a grid</sub></a></td><td align="center" valign="top"><a href="auto.md#auto-scattered"><img src="../images/cookbook/auto-scattered.png" width="250" alt="Scattered measurements"><br><sub>Scattered measurements</sub></a></td><td align="center" valign="top"><a href="auto.md#auto-incomplete-grid"><img src="../images/cookbook/auto-incomplete-grid.png" width="250" alt="A grid with missing points"><br><sub>A grid with missing points</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="auto.md#auto-trajectory"><img src="../images/cookbook/auto-trajectory.png" width="250" alt="A trajectory"><br><sub>A trajectory</sub></a></td></tr>
</table>

## [Axes, ticks and grids](axes.md)

<table>
<tr><td align="center" valign="top"><a href="axes.md#axes-matlab-style"><img src="../images/cookbook/axes-matlab-style.png" width="250" alt="MATLAB style"><br><sub>MATLAB style</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-matplotlib-style"><img src="../images/cookbook/axes-matplotlib-style.png" width="250" alt="matplotlib style"><br><sub>matplotlib style</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-minor-ticks-and-grid"><img src="../images/cookbook/axes-minor-ticks-and-grid.png" width="250" alt="Minor ticks and minor grid"><br><sub>Minor ticks and minor grid</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="axes.md#axes-ticks-in-dashed-grid"><img src="../images/cookbook/axes-ticks-in-dashed-grid.png" width="250" alt="Long inward ticks, dashed grid"><br><sub>Long inward ticks, dashed grid</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-full-box"><img src="../images/cookbook/axes-full-box.png" width="250" alt="Full box, ticks on both sides"><br><sub>Full box, ticks on both sides</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-selective-grid"><img src="../images/cookbook/axes-selective-grid.png" width="250" alt="Grid on some axes only"><br><sub>Grid on some axes only</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="axes.md#axes-limits-and-labels"><img src="../images/cookbook/axes-limits-and-labels.png" width="250" alt="Limits and labels"><br><sub>Limits and labels</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-equal-scale"><img src="../images/cookbook/axes-equal-scale.png" width="250" alt="Equal scale"><br><sub>Equal scale</sub></a></td><td align="center" valign="top"><a href="axes.md#axes-frameless"><img src="../images/cookbook/axes-frameless.png" width="250" alt="No axes"><br><sub>No axes</sub></a></td></tr>
</table>

## [Camera and views](camera.md)

<table>
<tr><td align="center" valign="top"><a href="camera.md#camera-top-view"><img src="../images/cookbook/camera-top-view.png" width="250" alt="Top view (XY)"><br><sub>Top view (XY)</sub></a></td><td align="center" valign="top"><a href="camera.md#camera-side-view"><img src="../images/cookbook/camera-side-view.png" width="250" alt="Side view (XZ)"><br><sub>Side view (XZ)</sub></a></td><td align="center" valign="top"><a href="camera.md#camera-from-below"><img src="../images/cookbook/camera-from-below.png" width="250" alt="Octant (azimuth and elevation)"><br><sub>Octant (azimuth and elevation)</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="camera.md#camera-perspective"><img src="../images/cookbook/camera-perspective.png" width="250" alt="Perspective"><br><sub>Perspective</sub></a></td><td align="center" valign="top"><a href="camera.md#camera-snap-rotation"><img src="../images/cookbook/camera-snap-rotation.png" width="250" alt="Snap the rotation to 15° steps"><br><sub>Snap the rotation to 15° steps</sub></a></td><td align="center" valign="top"><a href="camera.md#camera-cube-box"><img src="../images/cookbook/camera-cube-box.png" width="250" alt="Cubic box"><br><sub>Cubic box</sub></a></td></tr>
</table>

## [Lighting](lighting.md)

<table>
<tr><td align="center" valign="top"><a href="lighting.md#lighting-default"><img src="../images/cookbook/lighting-default.png" width="250" alt="Default light (camlight right)"><br><sub>Default light (camlight right)</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-headlight"><img src="../images/cookbook/lighting-headlight.png" width="250" alt="Headlight"><br><sub>Headlight</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-grazing"><img src="../images/cookbook/lighting-grazing.png" width="250" alt="Grazing light"><br><sub>Grazing light</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="lighting.md#lighting-fixed-in-scene"><img src="../images/cookbook/lighting-fixed-in-scene.png" width="250" alt="Light fixed in the scene"><br><sub>Light fixed in the scene</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-ambient"><img src="../images/cookbook/lighting-ambient.png" width="250" alt="Ambient light"><br><sub>Ambient light</sub></a></td><td align="center" valign="top"><a href="lighting.md#lighting-unlit"><img src="../images/cookbook/lighting-unlit.png" width="250" alt="Unlit"><br><sub>Unlit</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="lighting.md#lighting-colormap-lit-vs-unlit"><img src="../images/cookbook/lighting-colormap-lit-vs-unlit.png" width="250" alt="Colormap with and without light"><br><sub>Colormap with and without light</sub></a></td></tr>
</table>

## [Text](text.md)

<table>
<tr><td align="center" valign="top"><a href="text.md#text-annotations"><img src="../images/cookbook/text-annotations.png" width="250" alt="Title and corner annotations"><br><sub>Title and corner annotations</sub></a></td><td align="center" valign="top"><a href="text.md#text-point-labels"><img src="../images/cookbook/text-point-labels.png" width="250" alt="Labels on 3D points"><br><sub>Labels on 3D points</sub></a></td><td align="center" valign="top"><a href="text.md#text-plane-text"><img src="../images/cookbook/text-plane-text.png" width="250" alt="Text on 3D planes"><br><sub>Text on 3D planes</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="text.md#text-multi-line"><img src="../images/cookbook/text-multi-line.png" width="250" alt="Multi-line text"><br><sub>Multi-line text</sub></a></td></tr>
</table>

## [Legend and colorbar](legend-colorbar.md)

<table>
<tr><td align="center" valign="top"><a href="legend-colorbar.md#legend-colorbar-legend"><img src="../images/cookbook/legend-colorbar-legend.png" width="250" alt="Legend"><br><sub>Legend</sub></a></td><td align="center" valign="top"><a href="legend-colorbar.md#legend-colorbar-colorbar"><img src="../images/cookbook/legend-colorbar-colorbar.png" width="250" alt="Colorbar with a title"><br><sub>Colorbar with a title</sub></a></td><td align="center" valign="top"><a href="legend-colorbar.md#legend-colorbar-colorbar-for-line"><img src="../images/cookbook/legend-colorbar-colorbar-for-line.png" width="250" alt="Colorbar for a line"><br><sub>Colorbar for a line</sub></a></td></tr>
</table>

## [Colormaps and palettes](colors.md)

<table>
<tr><td align="center" valign="top"><a href="colors.md#colors-sequential"><img src="../images/cookbook/colors-sequential.png" width="250" alt="Sequential colormaps"><br><sub>Sequential colormaps</sub></a></td><td align="center" valign="top"><a href="colors.md#colors-diverging-and-others"><img src="../images/cookbook/colors-diverging-and-others.png" width="250" alt="Diverging, cyclic and rainbow colormaps"><br><sub>Diverging, cyclic and rainbow colormaps</sub></a></td><td align="center" valign="top"><a href="colors.md#colors-diverging"><img src="../images/cookbook/colors-diverging.png" width="250" alt="Diverging colormap with a centered range"><br><sub>Diverging colormap with a centered range</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="colors.md#colors-reversed-colormap"><img src="../images/cookbook/colors-reversed-colormap.png" width="250" alt="Reversed colormap"><br><sub>Reversed colormap</sub></a></td><td align="center" valign="top"><a href="colors.md#colors-custom-stepped"><img src="../images/cookbook/colors-custom-stepped.png" width="250" alt="Custom colormap with hard steps"><br><sub>Custom colormap with hard steps</sub></a></td><td align="center" valign="top"><a href="colors.md#colors-all-palettes"><img src="../images/cookbook/colors-all-palettes.png" width="250" alt="Palettes"><br><sub>Palettes</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="colors.md#colors-using-apalette"><img src="../images/cookbook/colors-using-apalette.png" width="250" alt="Choosing the palette of new plottables"><br><sub>Choosing the palette of new plottables</sub></a></td></tr>
</table>

## [Custom plottables](custom.md)

<table>
<tr><td align="center" valign="top"><a href="custom.md#custom-vortex-quiver"><img src="../images/cookbook/custom-vortex-quiver.png" width="250" alt="Quiver3D: velocity field of a vortex"><br><sub>Quiver3D: velocity field of a vortex</sub></a></td><td align="center" valign="top"><a href="custom.md#custom-biot-savart-pixels"><img src="../images/cookbook/custom-biot-savart-pixels.png" width="250" alt="Biot–Savart vortex: arrows in pixels"><br><sub>Biot–Savart vortex: arrows in pixels</sub></a></td><td align="center" valign="top"><a href="custom.md#custom-biot-savart-data"><img src="../images/cookbook/custom-biot-savart-data.png" width="250" alt="Biot–Savart vortex: arrows in model units"><br><sub>Biot–Savart vortex: arrows in model units</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="custom.md#custom-bubbles"><img src="../images/cookbook/custom-bubbles.png" width="250" alt="5D bubbles: x, y, z, color and size"><br><sub>5D bubbles: x, y, z, color and size</sub></a></td><td align="center" valign="top"><a href="custom.md#custom-biot-savart-pixels-by-magnitude"><img src="../images/cookbook/custom-biot-savart-pixels-by-magnitude.png" width="250" alt="Biot–Savart vortex: pixels proportional to |u|"><br><sub>Biot–Savart vortex: pixels proportional to |u|</sub></a></td></tr>
</table>

## [Mouse and keyboard](interaction.md)

<table>
<tr><td align="center" valign="top"><a href="interaction.md#interaction-left-button-rotates"><img src="../images/cookbook/interaction-left-button-rotates.png" width="250" alt="Rotate with the left button"><br><sub>Rotate with the left button</sub></a></td><td align="center" valign="top"><a href="interaction.md#interaction-click-to-select"><img src="../images/cookbook/interaction-click-to-select.png" width="250" alt="Click to select"><br><sub>Click to select</sub></a></td><td align="center" valign="top"><a href="interaction.md#interaction-lock-rotation"><img src="../images/cookbook/interaction-lock-rotation.png" width="250" alt="Lock the rotation"><br><sub>Lock the rotation</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="interaction.md#interaction-xyprobe"><img src="../images/cookbook/interaction-xyprobe.png" width="250" alt="Probe the surface from the XY plane"><br><sub>Probe the surface from the XY plane</sub></a></td><td align="center" valign="top"><a href="interaction.md#interaction-click-to-mark"><img src="../images/cookbook/interaction-click-to-mark.png" width="250" alt="Your own response: click to mark a point"><br><sub>Your own response: click to mark a point</sub></a></td><td align="center" valign="top"><a href="interaction.md#interaction-vertex-z"><img src="../images/cookbook/interaction-vertex-z.png" width="250" alt="Drag a vertex up and down"><br><sub>Drag a vertex up and down</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="interaction.md#interaction-move-objects"><img src="../images/cookbook/interaction-move-objects.png" width="250" alt="Move objects"><br><sub>Move objects</sub></a></td></tr>
</table>

## [CFD and geometry](cfd.md)

<table>
<tr><td align="center" valign="top"><a href="cfd.md#cfd-wing-pressure"><img src="../images/cookbook/cfd-wing-pressure.png" width="250" alt="NACA 0012 wing with Cp"><br><sub>NACA 0012 wing with Cp</sub></a></td><td align="center" valign="top"><a href="cfd.md#cfd-panel-body"><img src="../images/cookbook/cfd-panel-body.png" width="250" alt="Body with a panel mesh"><br><sub>Body with a panel mesh</sub></a></td><td align="center" valign="top"><a href="cfd.md#cfd-transparent-layers"><img src="../images/cookbook/cfd-transparent-layers.png" width="250" alt="Transparent layers"><br><sub>Transparent layers</sub></a></td></tr>
</table>

## [Moving and rotating](transform.md)

<table>
<tr><td align="center" valign="top"><a href="transform.md#transform-roll-pitch-yaw"><img src="../images/cookbook/transform-roll-pitch-yaw.png" width="250" alt="Roll, pitch and yaw"><br><sub>Roll, pitch and yaw</sub></a></td><td align="center" valign="top"><a href="transform.md#transform-parts"><img src="../images/cookbook/transform-parts.png" width="250" alt="Parts that move with the body"><br><sub>Parts that move with the body</sub></a></td><td align="center" valign="top"><a href="transform.md#transform-trajectory"><img src="../images/cookbook/transform-trajectory.png" width="250" alt="Poses along a trajectory"><br><sub>Poses along a trajectory</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="transform.md#transform-exaggerated-height"><img src="../images/cookbook/transform-exaggerated-height.png" width="250" alt="Exaggerated height, true-shaped aircraft"><br><sub>Exaggerated height, true-shaped aircraft</sub></a></td><td align="center" valign="top"><a href="transform.md#transform-player"><img src="../images/cookbook/transform-player.png" width="250" alt="Animation player"><br><sub>Animation player</sub></a></td><td align="center" valign="top"><a href="transform.md#transform-player-menu"><img src="../images/cookbook/transform-player-menu.png" width="250" alt="Player settings menu"><br><sub>Player settings menu</sub></a></td></tr>
</table>

## [Typed functions](expression.md)

<table>
<tr><td align="center" valign="top"><a href="expression.md#expression-sombrero"><img src="../images/cookbook/expression-sombrero.png" width="250" alt="Sombrero"><br><sub>Sombrero</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-interference"><img src="../images/cookbook/expression-interference.png" width="250" alt="Two-source interference"><br><sub>Two-source interference</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-spiral"><img src="../images/cookbook/expression-spiral.png" width="250" alt="Three-armed spiral"><br><sub>Three-armed spiral</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="expression.md#expression-ackley"><img src="../images/cookbook/expression-ackley.png" width="250" alt="Ackley function"><br><sub>Ackley function</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-rastrigin"><img src="../images/cookbook/expression-rastrigin.png" width="250" alt="Rastrigin function"><br><sub>Rastrigin function</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-himmelblau"><img src="../images/cookbook/expression-himmelblau.png" width="250" alt="Himmelblau function"><br><sub>Himmelblau function</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="expression.md#expression-monkey-saddle"><img src="../images/cookbook/expression-monkey-saddle.png" width="250" alt="Monkey saddle"><br><sub>Monkey saddle</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-rose"><img src="../images/cookbook/expression-rose.png" width="250" alt="Polar rose"><br><sub>Polar rose</sub></a></td><td align="center" valign="top"><a href="expression.md#expression-dunes"><img src="../images/cookbook/expression-dunes.png" width="250" alt="Dunes (creases with abs)"><br><sub>Dunes (creases with abs)</sub></a></td></tr>
</table>
