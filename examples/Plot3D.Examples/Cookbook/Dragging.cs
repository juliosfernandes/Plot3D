using System;
using System.Collections.Generic;
using Plot3D.Interactivity;
using Plot3D.Plottables;

namespace Plot3D.Examples.Recipes
{
    [CookbookCategory(13, "dragging", "Dragging data", "Custom mouse responses that edit the plot: drag a surface vertex up and down, or move whole objects. Try them in the demos; the response classes are in examples/Plot3D.Examples/Cookbook/Dragging.cs.")]
    public static class Dragging
    {
        [Recipe("Drag a vertex up and down", "Press on a node with the left button and drag: its z follows the mouse, so the vertex stays under the cursor (along the screen direction of the Z axis). The right button still rotates.")]
        public static void VertexZ(Plot plot)
        {
            var surface = plot.Add.Function(SampleData.Peaks, -3, 3, -3, 3, 21, 21);
            surface.ShowMarkers(MarkerShape.FilledCircle, 5);    // show the nodes you can grab
            surface.IsHighlightEnabled = true;                   // ring on the node under the mouse
            surface.ColormapRange = new CoordinateRange(-8, 8);  // colors do not shift while editing
            plot.Axes.SetLimitsZ(-10, 10);                       // fixed limits: the view does not rescale mid-drag
            plot.Add.Colorbar(surface, "z");

            // In an app: formsPlot.UserInputProcessor.UserActionResponses.Insert(0, new DragVertexZ(surface));
            RecipeInteractions.Add(plot, new DragVertexZ(surface));
        }

        [Recipe("Move objects", "Press on the cube, the pyramid or the sphere with the left button and drag it across the floor: the point you grabbed stays under the cursor. Hold Shift to lift or lower it instead.")]
        public static void MoveObjects(Plot plot)
        {
            var cube = Shapes3D.Box(plot, new Coordinates3D(-2.2, -1.5, 0), new Coordinates3D(-0.8, -0.1, 1.4), new Color(31, 119, 180));
            var pyramid = Shapes3D.Pyramid(plot, new Coordinates3D(1.6, -1.2, 0), 1.6, 1.8, new Color(255, 127, 14));
            var sphere = plot.Add.Sphere(new Coordinates3D(0.2, 1.8, 0.9), 0.9, 32, 20);
            sphere.SolidColor = new Color(44, 160, 44);
            sphere.ShowEdges = false;

            plot.Axes.SetLimits(-4, 4, -4, 4, 0, 3);
            plot.Axes.EqualScale = true;                       // a cube looks like a cube

            // In an app: formsPlot.UserInputProcessor.UserActionResponses.Insert(0, new DragObjects(cube, pyramid, new[] { sphere }));
            RecipeInteractions.Add(plot, new DragObjects(cube, pyramid, new[] { sphere }));
        }
    }

    /// <summary>
    /// Drags the z of the <see cref="Surface3D"/> node under the mouse. The node keeps the screen position the cursor
    /// had relative to it when pressed, measured along the screen direction of the Z axis.
    /// </summary>
    public class DragVertexZ : IUserActionResponse
    {
        private readonly Surface3D surface;
        private int i = -1, j;
        private Pixel grabOffset;

        public DragVertexZ(Surface3D surface) { this.surface = surface; }

        public ResponseInfo Execute(Plot plot, IUserAction action, KeyboardState keys)
        {
            var button = action as IMouseButtonAction;
            if (button != null && button.Button == StandardMouseButtons.Left)
            {
                if (button.IsPressed)
                {
                    HitTestResult hit = plot.HitTest(button.Pixel, 10);
                    if (hit == null || hit.Plottable != surface) return ResponseInfo.NoActionRequired;  // not ours: let others respond
                    i = hit.Index / surface.Ys.Length;
                    j = hit.Index % surface.Ys.Length;
                    Pixel node;
                    plot.TryGetPixel(Node(surface.Zs[i, j]), out node);
                    grabOffset = new Pixel(button.Pixel.X - node.X, button.Pixel.Y - node.Y);
                    return ResponseInfo.RefreshPrimary;   // primary: every action goes to us until the button is released
                }
                if (i < 0) return ResponseInfo.NoActionRequired;
                i = -1;
                return ResponseInfo.Refresh;              // not primary any more: the other responses work again
            }

            var mouse = action as IMouseAction;
            if (i < 0 || mouse == null) return ResponseInfo.NoActionRequired;
            var target = new Pixel(mouse.Pixel.X - grabOffset.X, mouse.Pixel.Y - grabOffset.Y);
            surface.Zs[i, j] = ScreenMath.SolveAlongZ(plot, Node, surface.Zs[i, j], target);
            surface.Invalidate();
            return ResponseInfo.RefreshPrimary;
        }

        public void ResetState(Plot plot) { i = -1; }

        private Coordinates3D Node(double z) { return new Coordinates3D(surface.Xs[i], surface.Ys[j], z); }
    }

    /// <summary>
    /// Moves groups of <see cref="ParametricSurface3D"/> (an object made of several faces) by dragging any of them.
    /// The grabbed point slides on the horizontal plane through it and stays under the cursor; with Shift it moves
    /// along Z.
    /// </summary>
    public class DragObjects : IUserActionResponse
    {
        private readonly List<ParametricSurface3D[]> objects = new List<ParametricSurface3D[]>();
        private ParametricSurface3D[] dragged;
        private Coordinates3D grab;   // the grabbed point, moved along with the object

        public DragObjects(params ParametricSurface3D[][] objects) { this.objects.AddRange(objects); }

        public ResponseInfo Execute(Plot plot, IUserAction action, KeyboardState keys)
        {
            var button = action as IMouseButtonAction;
            if (button != null && button.Button == StandardMouseButtons.Left)
            {
                if (button.IsPressed)
                {
                    HitTestResult hit = plot.HitTest(button.Pixel, 4);
                    dragged = hit == null ? null : objects.Find(o => Array.IndexOf(o, hit.Plottable) >= 0);
                    if (dragged == null) return ResponseInfo.NoActionRequired;
                    grab = hit.Coordinates;              // the point on the face under the cursor
                    return ResponseInfo.RefreshPrimary;
                }
                if (dragged == null) return ResponseInfo.NoActionRequired;
                dragged = null;
                return ResponseInfo.Refresh;
            }

            var mouse = action as IMouseAction;
            if (dragged == null || mouse == null) return ResponseInfo.NoActionRequired;

            Coordinates3D moved;
            if (keys.IsPressed(StandardKeys.Shift))
            {
                double z = ScreenMath.SolveAlongZ(plot, v => new Coordinates3D(grab.X, grab.Y, v), grab.Z, mouse.Pixel);
                moved = new Coordinates3D(grab.X, grab.Y, z);
            }
            else if (!ScreenMath.SolveOnHorizontalPlane(plot, grab, mouse.Pixel, out moved))
                return ResponseInfo.RefreshPrimary;      // looking along the plane: no well-defined position

            double dx = moved.X - grab.X, dy = moved.Y - grab.Y, dz = moved.Z - grab.Z;
            foreach (ParametricSurface3D face in dragged)
            {
                for (int a = 0; a < face.Nu; a++)
                    for (int b = 0; b < face.Nv; b++)
                    {
                        face.Xs[a, b] += dx;
                        face.Ys[a, b] += dy;
                        face.Zs[a, b] += dz;
                    }
                face.Invalidate();
            }
            grab = moved;
            return ResponseInfo.RefreshPrimary;
        }

        public void ResetState(Plot plot) { dragged = null; }
    }

    /// <summary>Screen-space solvers built on <see cref="Plot.TryGetPixel"/> (exact for orthographic views).</summary>
    public static class ScreenMath
    {
        /// <summary>
        /// The z for which <paramref name="point"/>(z) projects closest to <paramref name="target"/>, moving only
        /// along the screen direction of the Z axis. Keeps <paramref name="z"/> when Z points at the viewer.
        /// </summary>
        public static double SolveAlongZ(Plot plot, Func<double, Coordinates3D> point, double z, Pixel target)
        {
            double h = Step(plot.Axes.ZAxis.Range);
            for (int k = 0; k < 3; k++)   // one step is exact in orthographic projection; a few more for perspective
            {
                Pixel p0, p1;
                if (!plot.TryGetPixel(point(z), out p0) || !plot.TryGetPixel(point(z + h), out p1)) break;
                double ux = (p1.X - p0.X) / h, uy = (p1.Y - p0.Y) / h, len2 = ux * ux + uy * uy;
                if (len2 < 1e-9) break;
                z += ((target.X - p0.X) * ux + (target.Y - p0.Y) * uy) / len2;
            }
            return z;
        }

        /// <summary>The point of the horizontal plane through <paramref name="start"/> that projects onto <paramref name="target"/>.</summary>
        public static bool SolveOnHorizontalPlane(Plot plot, Coordinates3D start, Pixel target, out Coordinates3D result)
        {
            double hx = Step(plot.Axes.XAxis.Range), hy = Step(plot.Axes.YAxis.Range);
            double x = start.X, y = start.Y;
            result = start;
            for (int k = 0; k < 3; k++)   // Newton on the 2×2 screen Jacobian
            {
                Pixel p, px, py;
                if (!plot.TryGetPixel(new Coordinates3D(x, y, start.Z), out p)
                    || !plot.TryGetPixel(new Coordinates3D(x + hx, y, start.Z), out px)
                    || !plot.TryGetPixel(new Coordinates3D(x, y + hy, start.Z), out py)) return false;
                double a = (px.X - p.X) / hx, b = (py.X - p.X) / hy;
                double c = (px.Y - p.Y) / hx, d = (py.Y - p.Y) / hy;
                double det = a * d - b * c;
                if (Math.Abs(det) < 1e-6) return false;
                double ex = target.X - p.X, ey = target.Y - p.Y;
                x += (d * ex - b * ey) / det;
                y += (a * ey - c * ex) / det;
            }
            result = new Coordinates3D(x, y, start.Z);
            return true;
        }

        private static double Step(CoordinateRange range)
        {
            double span = range.Span;
            return span > 0 && !double.IsNaN(span) ? span * 1e-3 : 1e-3;
        }
    }

    /// <summary>Flat-shaded solids: one <see cref="ParametricSurface3D"/> per face, so edges stay sharp.</summary>
    public static class Shapes3D
    {
        public static ParametricSurface3D[] Box(Plot plot, Coordinates3D min, Coordinates3D max, Color color)
        {
            double x0 = min.X, y0 = min.Y, z0 = min.Z, x1 = max.X, y1 = max.Y, z1 = max.Z;
            return new[]
            {
                Quad(plot, color, x0, y0, z0, x1, y0, z0, x1, y1, z0, x0, y1, z0),   // bottom
                Quad(plot, color, x0, y0, z1, x1, y0, z1, x1, y1, z1, x0, y1, z1),   // top
                Quad(plot, color, x0, y0, z0, x1, y0, z0, x1, y0, z1, x0, y0, z1),   // front
                Quad(plot, color, x0, y1, z0, x1, y1, z0, x1, y1, z1, x0, y1, z1),   // back
                Quad(plot, color, x0, y0, z0, x0, y1, z0, x0, y1, z1, x0, y0, z1),   // left
                Quad(plot, color, x1, y0, z0, x1, y1, z0, x1, y1, z1, x1, y0, z1),   // right
            };
        }

        public static ParametricSurface3D[] Pyramid(Plot plot, Coordinates3D baseCenter, double size, double height, Color color)
        {
            double h = size / 2, cx = baseCenter.X, cy = baseCenter.Y, z = baseCenter.Z, tz = z + height;
            var faces = new List<ParametricSurface3D>
            {
                Quad(plot, color, cx - h, cy - h, z, cx + h, cy - h, z, cx + h, cy + h, z, cx - h, cy + h, z),   // base
            };
            double[,] corners = { { -h, -h }, { h, -h }, { h, h }, { -h, h } };
            for (int k = 0; k < 4; k++)
            {
                int n = (k + 1) % 4;
                faces.Add(Quad(plot, color,
                    cx + corners[k, 0], cy + corners[k, 1], z, cx + corners[n, 0], cy + corners[n, 1], z,
                    cx, cy, tz, cx, cy, tz));                                                                  // side (apex twice)
            }
            return faces.ToArray();
        }

        private static ParametricSurface3D Quad(Plot plot, Color color, params double[] p)
        {
            // corners in order around the face (x, y, z each): grid rows (c0 c1) and (c3 c2)
            var xs = new[,] { { p[0], p[3] }, { p[9], p[6] } };
            var ys = new[,] { { p[1], p[4] }, { p[10], p[7] } };
            var zs = new[,] { { p[2], p[5] }, { p[11], p[8] } };
            var face = plot.Add.ParametricSurface(xs, ys, zs);
            face.SolidColor = color;
            face.ShowEdges = true;
            face.EdgeLineStyle.Color = new Color(0, 0, 0, 140);
            return face;
        }
    }

    /// <summary>
    /// Mouse responses a recipe wants installed. A recipe only receives a <see cref="Plot"/>, while responses belong to
    /// the control, so the demos call <see cref="Apply"/> after creating a recipe's plot.
    /// </summary>
    public static class RecipeInteractions
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Plot, List<IUserActionResponse>> Table =
            new System.Runtime.CompilerServices.ConditionalWeakTable<Plot, List<IUserActionResponse>>();

        public static void Add(Plot plot, IUserActionResponse response)
        {
            Table.GetOrCreateValue(plot).Add(response);
        }

        /// <summary>Restores the default responses, then puts the plot's own responses first.</summary>
        public static void Apply(Plot plot, UserInputProcessor input)
        {
            input.RestoreDefaults();
            List<IUserActionResponse> responses;
            if (!Table.TryGetValue(plot, out responses)) return;
            for (int k = responses.Count - 1; k >= 0; k--) input.UserActionResponses.Insert(0, responses[k]);
        }
    }
}
