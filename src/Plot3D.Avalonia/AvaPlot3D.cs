using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Plot3D.Interactivity;
using P3 = Plot3D;

namespace Plot3D.Avalonia
{
    /// <summary>How <see cref="AvaPlot3D"/> draws.</summary>
    public enum AvaPlotRendering
    {
        /// <summary>OpenGL when the platform offers it, Skia otherwise (or if OpenGL fails).</summary>
        Auto,

        /// <summary>OpenGL only (desktop GL 3.3 or OpenGL ES 3.0 through ANGLE).</summary>
        OpenGL,

        /// <summary>Skia (software painter's algorithm), also used in headless tests.</summary>
        Skia,
    }

    /// <summary>
    /// Avalonia control that hosts a <see cref="P3.Plot"/> (like ScottPlot.Avalonia.AvaPlot). Mouse, wheel and keys go
    /// to the <see cref="UserInputProcessor"/> (same interactions as the WinForms control); drawing uses OpenGL
    /// (<see cref="GlPlotView"/>) and falls back to Skia (<see cref="SkiaPlotView"/>).
    /// Pixels are physical (logical size × render scaling), as in the WinForms control.
    /// </summary>
    public class AvaPlot3D : Border, IPlotControl3D
    {
        public static readonly StyledProperty<AvaPlotRendering> RenderingProperty =
            AvaloniaProperty.Register<AvaPlot3D, AvaPlotRendering>(nameof(Rendering), AvaPlotRendering.Auto);

        private Control view;

        public AvaPlot3D()
        {
            Plot = new P3.Plot();
            UserInputProcessor = new UserInputProcessor(this);
            Background = Brushes.Transparent;   // hit-testable everywhere
            Focusable = true;
            ClipToBounds = true;
        }

        public P3.Plot Plot { get; private set; }

        public UserInputProcessor UserInputProcessor { get; private set; }

        public AvaPlotRendering Rendering
        {
            get { return GetValue(RenderingProperty); }
            set { SetValue(RenderingProperty, value); }
        }

        /// <summary>What is drawing right now: "OpenGL 4.5 ...", "OpenGL ES 3.0 ...", "Skia" (empty before the first frame).</summary>
        public string ActiveRenderer { get; internal set; } = "";

        /// <summary>Raised when <see cref="ActiveRenderer"/> changes (e.g. after a fallback to Skia).</summary>
        public event EventHandler ActiveRendererChanged;

        internal void OnActiveRenderer(string name)
        {
            if (ActiveRenderer == name) return;
            ActiveRenderer = name;
            ActiveRendererChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Replaces the plot (the old one is disposed, with the GL context current when needed).</summary>
        public void Reset(P3.Plot plot)
        {
            if (plot == null) throw new ArgumentNullException(nameof(plot));
            var old = Plot;
            Plot = plot;
            if (view is GlPlotView gl) gl.DisposeLater(old);
            else old?.Dispose();
            UserInputProcessor.Reset();
            Refresh();
        }

        /// <summary>Requests a repaint (any thread).</summary>
        public void Refresh()
        {
            if (!Dispatcher.UIThread.CheckAccess())
            {
                Dispatcher.UIThread.Post(Refresh);
                return;
            }
            if (view is GlPlotView gl) gl.RequestNextFrameRendering();
            else view?.InvalidateVisual();
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            if (view == null) CreateView(Rendering == AvaPlotRendering.Skia ? AvaPlotRendering.Skia : AvaPlotRendering.OpenGL);
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == RenderingProperty && view != null)
                CreateView(Rendering == AvaPlotRendering.Skia ? AvaPlotRendering.Skia : AvaPlotRendering.OpenGL);
        }

        private void CreateView(AvaPlotRendering mode)
        {
            if (view is GlPlotView old) old.Detach();
            if (mode == AvaPlotRendering.Skia)
            {
                view = new SkiaPlotView(this);
                OnActiveRenderer("Skia");
            }
            else
            {
                view = new GlPlotView(this);
                // no OpenGL at all (no context is ever created): fall back after a short wait in Auto mode
                DispatcherTimer.RunOnce(() =>
                {
                    if (view is GlPlotView gl && !gl.HasRendered && Rendering == AvaPlotRendering.Auto) FallBackToSkia("no OpenGL frame");
                }, TimeSpan.FromSeconds(2));
            }
            Child = view;
        }

        /// <summary>Called by the GL view when OpenGL cannot be used (missing, too old, shader errors...).</summary>
        internal void FallBackToSkia(string reason)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (Rendering == AvaPlotRendering.OpenGL || view is SkiaPlotView) return;
                LastFallbackReason = reason;
                Plot.RenderManager.Backend = null;
                CreateView(AvaPlotRendering.Skia);
            });
        }

        /// <summary>Why the control fell back to Skia, if it did.</summary>
        public string LastFallbackReason { get; private set; }

        internal double Scaling { get { return VisualRoot?.RenderScaling ?? 1.0; } }

        internal PixelSize PhysicalSize
        {
            get
            {
                double s = Scaling;
                return new PixelSize(Math.Max(1, (int)Math.Round(Bounds.Width * s)), Math.Max(1, (int)Math.Round(Bounds.Height * s)));
            }
        }

        #region Input

        private Pixel ToPixel(PointerEventArgs e)
        {
            Point p = e.GetPosition(this);
            double s = Scaling;
            return new Pixel((float)(p.X * s), (float)(p.Y * s));
        }

        private static P3.Interactivity.MouseButton ToButton(PointerUpdateKind kind)
        {
            switch (kind)
            {
                case PointerUpdateKind.LeftButtonPressed: case PointerUpdateKind.LeftButtonReleased: return StandardMouseButtons.Left;
                case PointerUpdateKind.RightButtonPressed: case PointerUpdateKind.RightButtonReleased: return StandardMouseButtons.Right;
                case PointerUpdateKind.MiddleButtonPressed: case PointerUpdateKind.MiddleButtonReleased: return StandardMouseButtons.Middle;
                default: return null;
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            Focus();
            var button = ToButton(e.GetCurrentPoint(this).Properties.PointerUpdateKind);
            if (button == null) return;
            e.Pointer.Capture(this);
            UserInputProcessor.ProcessMouseDown(ToPixel(e), button);
            e.Handled = true;
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            var button = ToButton(e.GetCurrentPoint(this).Properties.PointerUpdateKind);
            if (button != null) UserInputProcessor.ProcessMouseUp(ToPixel(e), button);
            e.Pointer.Capture(null);
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            UserInputProcessor.ProcessMouseMove(ToPixel(e));
        }

        protected override void OnPointerExited(PointerEventArgs e)
        {
            base.OnPointerExited(e);
            UserInputProcessor.ProcessMouseLeave();
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);
            // WinForms reports 120 per notch; Avalonia reports 1
            UserInputProcessor.ProcessMouseWheel(ToPixel(e), (int)Math.Round(e.Delta.Y * 120));
            e.Handled = true;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            UserInputProcessor.ProcessKeyDown(ToKey(e.Key));
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            UserInputProcessor.ProcessKeyUp(ToKey(e.Key));
        }

        protected override void OnLostFocus(global::Avalonia.Interactivity.RoutedEventArgs e)
        {
            base.OnLostFocus(e);
            UserInputProcessor.ProcessLostFocus();
        }

        private static P3.Interactivity.Key ToKey(global::Avalonia.Input.Key key)
        {
            switch (key)
            {
                case global::Avalonia.Input.Key.LeftShift: case global::Avalonia.Input.Key.RightShift: return StandardKeys.Shift;
                case global::Avalonia.Input.Key.LeftCtrl: case global::Avalonia.Input.Key.RightCtrl: return StandardKeys.Control;
                case global::Avalonia.Input.Key.LeftAlt: case global::Avalonia.Input.Key.RightAlt: return StandardKeys.Alt;
                case global::Avalonia.Input.Key.Escape: return StandardKeys.Escape;
                case global::Avalonia.Input.Key.Home: return StandardKeys.Home;
            }
            if (key >= global::Avalonia.Input.Key.A && key <= global::Avalonia.Input.Key.Z)
                return StandardKeys.Character((char)('A' + (key - global::Avalonia.Input.Key.A)));
            if (key >= global::Avalonia.Input.Key.D0 && key <= global::Avalonia.Input.Key.D9)
                return StandardKeys.Character((char)('0' + (key - global::Avalonia.Input.Key.D0)));
            if (key >= global::Avalonia.Input.Key.NumPad0 && key <= global::Avalonia.Input.Key.NumPad9)
                return StandardKeys.Character((char)('0' + (key - global::Avalonia.Input.Key.NumPad0)));
            return new P3.Interactivity.Key(key.ToString());
        }

        #endregion
    }
}
