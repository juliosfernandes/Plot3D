using System;
using System.Collections.Generic;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Plot3D.Rendering.OpenGL;
using P3 = Plot3D;

namespace Plot3D.Avalonia
{
    /// <summary>
    /// OpenGL path of <see cref="AvaPlot3D"/>: the plot is drawn with <see cref="OpenGlBackend"/> into a multisampled
    /// <see cref="GlFramebuffer"/> (depth + MSAA, which Avalonia's framebuffer may lack) and blitted into the
    /// framebuffer Avalonia composites. On Windows Avalonia usually gives an OpenGL ES 3.0 context (ANGLE), so the
    /// backend picks <see cref="GlProfile.Es30"/> from the context's version string.
    /// </summary>
    public class GlPlotView : OpenGlControlBase
    {
        private readonly AvaPlot3D owner;
        private readonly List<P3.Plot> toDispose = new List<P3.Plot>();
        private GlFramebuffer target;
        private GlProfile profile;
        private bool failed;

        internal GlPlotView(AvaPlot3D owner)
        {
            this.owner = owner;
        }

        /// <summary>True once a frame was drawn with OpenGL.</summary>
        public bool HasRendered { get; private set; }

        /// <summary>MSAA samples for the offscreen framebuffer.</summary>
        public static int Samples = 4;

        internal void DisposeLater(P3.Plot plot)
        {
            if (plot != null) lock (toDispose) toDispose.Add(plot);
            RequestNextFrameRendering();
        }

        internal void Detach() { failed = true; }

        protected override void OnOpenGlInit(GlInterface gl)
        {
            try
            {
                GL.Load(gl.GetProcAddress);
                string version = GL.GetString(0x1F02) ?? "";
                profile = version.IndexOf("OpenGL ES", StringComparison.OrdinalIgnoreCase) >= 0 ? GlProfile.Es30 : GlProfile.Core33;
                owner.OnActiveRenderer((profile == GlProfile.Es30 ? "OpenGL ES: " : "OpenGL: ") + version);
                target = new GlFramebuffer(Samples);
            }
            catch (Exception ex)
            {
                Fail("OpenGL init: " + ex.Message);
            }
        }

        protected override void OnOpenGlRender(GlInterface gl, int fb)
        {
            if (failed) return;
            try
            {
                lock (toDispose)
                {
                    foreach (var p in toDispose) p.Dispose();
                    toDispose.Clear();
                }
                P3.Plot plot = owner.Plot;
                if (!(plot.RenderManager.Backend is OpenGlBackend backend) || backend.Profile != profile)
                    plot.RenderManager.Backend = new OpenGlBackend(null, profile);   // functions loaded in OnOpenGlInit

                PixelSize size = owner.PhysicalSize;
                target.Begin(size.Width, size.Height);
                plot.Render(size.Width, size.Height);
                target.BlitTo(fb);
                HasRendered = true;
            }
            catch (Exception ex)
            {
                Fail("OpenGL render: " + ex.Message);
            }
        }

        protected override void OnOpenGlDeinit(GlInterface gl)
        {
            try
            {
                if (owner.Plot.RenderManager.Backend is OpenGlBackend backend)
                {
                    backend.Dispose();
                    owner.Plot.RenderManager.Backend = null;
                }
                target?.Dispose();
                target = null;
            }
            catch
            {
                // the context is going away: nothing else to release
            }
        }

        protected override void OnOpenGlLost()
        {
            Fail("OpenGL context lost");
        }

        private void Fail(string reason)
        {
            failed = true;
            owner.FallBackToSkia(reason);
        }
    }
}
