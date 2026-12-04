using System;
using System.Collections.Generic;
using Plot3D.Colormaps;
using Plot3D.Plottables;
using Plot3D.Rendering;

namespace Plot3D.Examples
{
    /// <summary>
    /// Example of a user-defined plottable: a 3D vector field drawn as arrows colored by magnitude.
    /// <para>
    /// Plottable3DBase does the bookkeeping (visibility, axes, legend text, geometry caching, selection and hover
    /// drawing). A subclass only says what its data limits are, how to build its geometry (in data units, once per
    /// data change) and how to draw it (every frame, through <c>rp.Graphics</c>, so it works with OpenGL, SVG, Skia
    /// and PDF). Implementing <see cref="IHitTestable"/>/<see cref="ISelectable"/> adds hover and click selection.
    /// </para>
    /// </summary>
    public class Quiver3D : Plottable3DBase, IHitTestable, ISelectable, IHasColorAxis
    {
        private readonly MeshData arrows = new MeshData();
        private Coordinates3D[] origins;
        private Coordinates3D[] vectors;

        public Quiver3D(Coordinates3D[] origins, Coordinates3D[] vectors)
        {
            SetData(origins, vectors);
        }

        /// <summary>Arrow length = vector × Scale (data units).</summary>
        public double Scale { get; set; } = 1;

        /// <summary>Arrowhead length as a fraction of the arrow.</summary>
        public double HeadFraction { get; set; } = 0.3;

        public float LineWidth { get; set; } = 1.5f;

        public IColormap Colormap { get; set; } = new Viridis();

        public void SetData(Coordinates3D[] origins, Coordinates3D[] vectors)
        {
            if (origins == null || vectors == null || origins.Length != vectors.Length)
                throw new ArgumentException("origins and vectors must have the same length");
            this.origins = origins;
            this.vectors = vectors;
            ClearSelection();
            Invalidate(); // geometry is rebuilt once, at the start of the next frame
        }

        public CoordinateRange GetColorRange()
        {
            var range = CoordinateRange.NotSet;
            foreach (var v in vectors) range = range.Expanded(Length(v));
            return range;
        }

        // 1) data limits: used by autoscale
        public override AxisLimits3D GetAxisLimits()
        {
            var limits = AxisLimits3D.NoLimits;
            for (int i = 0; i < origins.Length; i++)
            {
                Coordinates3D o = origins[i], v = vectors[i];
                limits = limits.Expand(o.X, o.Y, o.Z);
                limits = limits.Expand(o.X + v.X * Scale, o.Y + v.Y * Scale, o.Z + v.Z * Scale);
            }
            return limits;
        }

        // 2) geometry, in data units: called only when the data changed, never when the camera moves
        protected override void BuildGeometry()
        {
            var positions = new List<float>();
            var colors = new List<float>();
            CoordinateRange range = GetColorRange();

            for (int i = 0; i < origins.Length; i++)
            {
                Coordinates3D o = origins[i], v = vectors[i];
                double length = Length(v);
                if (length <= 0) continue;
                var tip = new Coordinates3D(o.X + v.X * Scale, o.Y + v.Y * Scale, o.Z + v.Z * Scale);

                // two head segments in the plane of the arrow and a perpendicular direction
                double dx = v.X / length, dy = v.Y / length, dz = v.Z / length;
                double px = -dy, py = dx, pz = 0;                       // perpendicular (any)
                if (Math.Abs(dz) > 0.9) { px = 1; py = 0; pz = 0; }
                double pl = Math.Sqrt(px * px + py * py + pz * pz);
                px /= pl; py /= pl; pz /= pl;
                double h = length * Scale * HeadFraction;

                Color c = Colormap.GetColor(range.Normalize(length));
                Action<Coordinates3D> add = p =>
                {
                    positions.Add((float)p.X); positions.Add((float)p.Y); positions.Add((float)p.Z);
                    colors.Add(c.R / 255f); colors.Add(c.G / 255f); colors.Add(c.B / 255f); colors.Add(c.A / 255f);
                };

                add(o); add(tip);                                       // shaft
                add(tip); add(new Coordinates3D(tip.X - h * (dx - 0.4 * px), tip.Y - h * (dy - 0.4 * py), tip.Z - h * (dz - 0.4 * pz)));
                add(tip); add(new Coordinates3D(tip.X - h * (dx + 0.4 * px), tip.Y - h * (dy + 0.4 * py), tip.Z - h * (dz + 0.4 * pz)));
            }
            arrows.Set(positions.ToArray(), colors.ToArray());
        }

        // 3) drawing, every frame: just hand the cached mesh to the backend
        public override void Render(RenderPack rp)
        {
            Prepare(rp); // no-op unless the data changed
            rp.Graphics.Draw(arrows, PrimitiveKind.Lines, Axes.DataToClip, new DrawStyle { LineWidth = LineWidth });
            RenderInteractionOverlays(rp); // hover ring + selection markers from the base class
        }

        // 4) interaction: elements are the arrow origins
        public HitTestResult HitTest(Pixel pixel, float tolerancePx)
        {
            return HitTestElements(pixel, tolerancePx, origins.Length);
        }

        protected override Coordinates3D GetElementCoordinates(int index) { return origins[index]; }

        protected override LegendItem CreateLegendItem()
        {
            return new LegendItem { LabelText = LegendText, LineColor = Colormap.GetColor(0.7), LineWidth = 2 };
        }

        private static double Length(Coordinates3D v) { return Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z); }
    }
}
