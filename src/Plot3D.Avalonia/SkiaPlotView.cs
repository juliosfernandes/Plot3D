using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Plot3D.Skia;

namespace Plot3D.Avalonia
{
    /// <summary>
    /// Skia path of <see cref="AvaPlot3D"/>: the plot is rendered on the UI thread into a fresh
    /// <see cref="SkiaBackend"/> (primitives only), and painted on Avalonia's render thread through its Skia canvas.
    /// Each frame owns its backend, so the two threads never share mutable state.
    /// </summary>
    public class SkiaPlotView : Control
    {
        private readonly AvaPlot3D owner;

        internal SkiaPlotView(AvaPlot3D owner)
        {
            this.owner = owner;
        }

        public override void Render(DrawingContext context)
        {
            double scaling = owner.Scaling;
            Plot3D.PixelSize size = owner.PhysicalSize;
            var backend = new SkiaBackend();
            owner.Plot.RenderScreen(backend, size.Width, size.Height);
            context.Custom(new PlotDrawOperation(new Rect(Bounds.Size), backend, scaling));
        }

        private sealed class PlotDrawOperation : ICustomDrawOperation
        {
            private readonly SkiaBackend backend;
            private readonly double scaling;

            public PlotDrawOperation(Rect bounds, SkiaBackend backend, double scaling)
            {
                Bounds = bounds;
                this.backend = backend;
                this.scaling = scaling;
            }

            public Rect Bounds { get; }

            public bool HitTest(Point p) { return Bounds.Contains(p); }

            public bool Equals(ICustomDrawOperation other) { return ReferenceEquals(this, other); }

            public void Render(ImmediateDrawingContext context)
            {
                var lease = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
                if (lease == null) return;
                using (var api = lease.Lease())
                {
                    var canvas = api.SkCanvas;
                    canvas.Save();
                    canvas.Scale((float)(1 / scaling));   // the plot was laid out in physical pixels
                    backend.Paint(canvas);
                    canvas.Restore();
                }
            }

            public void Dispose() { }
        }
    }
}
