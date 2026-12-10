using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.Themes.Fluent;
using Plot3D.Avalonia;
using Plot3D.Examples;

namespace Plot3D.AvaloniaTests
{
    public class App : Application
    {
        public override void Initialize() { Styles.Add(new FluentTheme()); }
    }

    /// <summary>
    /// Avalonia without a display: AvaPlot3D in a headless window (Skia drawing), a captured frame saved as PNG and
    /// checked for content, then a left-button drag that must rotate the camera like in the WinForms control.
    /// </summary>
    public static class Program
    {
        private static int failures;

        public static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : "avalonia-output";
            Directory.CreateDirectory(outDir);
            AppBuilder.Configure<App>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();

            var plotControl = new AvaPlot3D { Rendering = AvaPlotRendering.Skia };
            plotControl.Reset(Cookbook.Get("axes-matlab-style").CreatePlot());
            var window = new Window { Width = 800, Height = 600, Content = plotControl };
            window.Show();
            Pump();

            var frame = window.CaptureRenderedFrame();
            Check("frame captured", frame != null);
            if (frame != null)
            {
                string path = Path.Combine(outDir, "avaplot-skia.png");
                frame.Save(path);
                Console.WriteLine("saved {0} ({1}x{2})", path, frame.PixelSize.Width, frame.PixelSize.Height);
                Check("PNG written", new FileInfo(path).Length > 10000);
            }
            Console.WriteLine("renderer: " + plotControl.ActiveRenderer);
            Check("Skia renderer active", plotControl.ActiveRenderer == "Skia");

            // right drag rotates (azimuth changes), wheel zooms
            float azimuth = plotControl.Plot.Camera.Azimuth;
            window.MouseDown(new Point(400, 300), MouseButton.Right);
            window.MouseMove(new Point(460, 300));
            window.MouseUp(new Point(460, 300), MouseButton.Right);
            Pump();
            Console.WriteLine("azimuth {0} -> {1}", azimuth, plotControl.Plot.Camera.Azimuth);
            Check("right drag rotates the camera", Math.Abs(plotControl.Plot.Camera.Azimuth - azimuth) > 1);

            var frame2 = window.CaptureRenderedFrame();
            if (frame2 != null) frame2.Save(Path.Combine(outDir, "avaplot-skia-rotated.png"));

            Console.WriteLine(failures == 0 ? "AVALONIA TESTS PASSED" : "AVALONIA TESTS FAILED: " + failures);
            return failures == 0 ? 0 : 1;
        }

        private static void Pump()
        {
            for (int i = 0; i < 5; i++)
            {
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            }
        }

        private static void Check(string what, bool ok)
        {
            Console.WriteLine((ok ? "ok   " : "FAIL ") + what);
            if (!ok) failures++;
        }
    }
}
