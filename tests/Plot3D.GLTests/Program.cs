using System;
using System.IO;
using System.Runtime.InteropServices;
using Plot3D.Examples;
using Plot3D.Rendering.OpenGL;

namespace Plot3D.GLTests
{
    /// <summary>
    /// Renders every cookbook recipe with the OpenGL backend in an offscreen OSMesa context (Mesa llvmpipe, no GPU,
    /// Linux) and writes each frame as raw RGBA (bottom-up rows) to the output folder; tools/gl_frames_to_png.py
    /// converts them and compares with the Skia baseline. Roadmap phase 2: the OpenGL backend tested on CI.
    ///
    ///     mono Plot3D.GLTests.exe gl-output [width height]
    /// </summary>
    internal static class Program
    {
        private const string OSMesa = "libOSMesa.so.8";

        [DllImport(OSMesa)] private static extern IntPtr OSMesaCreateContextAttribs(int[] attribs, IntPtr shareList);
        [DllImport(OSMesa)] private static extern bool OSMesaMakeCurrent(IntPtr ctx, IntPtr buffer, int type, int width, int height);
        [DllImport(OSMesa)] private static extern IntPtr OSMesaGetProcAddress(string name);
        [DllImport(OSMesa)] private static extern void OSMesaDestroyContext(IntPtr ctx);

        private static int Main(string[] args)
        {
            if (args.Length > 1 && args[0] == "shaders")
            {
                // writes the shader sources of both profiles (no GL context needed), for glslangValidator
                foreach (GlProfile p in new[] { GlProfile.Core33, GlProfile.Es30 })
                {
                    string dir = Path.Combine(args[1], p.ToString());
                    Directory.CreateDirectory(dir);
                    foreach (var kv in OpenGlBackend.GetShaderSources(p)) File.WriteAllText(Path.Combine(dir, kv.Key), kv.Value);
                }
                Console.WriteLine("shaders written to " + args[1]);
                return 0;
            }
            string outDir = args.Length > 0 ? args[0] : "gl-output";
            int width = args.Length > 2 ? int.Parse(args[1]) : 800, height = args.Length > 2 ? int.Parse(args[2]) : 600;
            // fourth argument "es": GLSL 300 es shaders and the ES feature set (Mesa runs them on a desktop context)
            GlProfile profile = args.Length > 3 && args[3] == "es" ? GlProfile.Es30 : GlProfile.Core33;
            // fifth argument "fbo": draw into a multisampled GlFramebuffer and blit it to the default framebuffer
            // (the path the Avalonia and WPF controls use)
            bool offscreen = args.Length > 4 && args[4] == "fbo";
            Console.WriteLine("profile: " + profile);
            Directory.CreateDirectory(outDir);

            // RGBA, 24-bit depth, OpenGL 3.3 core profile
            int[] attribs = { 0x22, 0x1908, 0x30, 24, 0x33, 0x34, 0x36, 3, 0x37, 3, 0 };
            IntPtr context = OSMesaCreateContextAttribs(attribs, IntPtr.Zero);
            if (context == IntPtr.Zero) { Console.WriteLine("FAIL: no OSMesa context"); return 1; }
            IntPtr buffer = Marshal.AllocHGlobal(width * height * 4);
            if (!OSMesaMakeCurrent(context, buffer, 0x1401, width, height)) { Console.WriteLine("FAIL: OSMesaMakeCurrent"); return 1; }

            GL.Load(OSMesaGetProcAddress);
            Console.WriteLine("OpenGL {0} | {1} | GLSL {2}", GL.GetString(0x1F02), GL.GetString(0x1F01), GL.GetString(0x8B8C));

            int failures = 0;
            var pixels = new byte[width * height * 4];
            foreach (Recipe recipe in Cookbook.All)
            {
                try
                {
                    Plot plot = recipe.CreatePlot();
                    plot.RenderManager.Backend = new OpenGlBackend(null, profile);
                    if (offscreen)
                    {
                        using (var target = new GlFramebuffer(4))
                        {
                            target.Begin(width, height);
                            plot.Render(width, height);
                            target.BlitTo(0);
                        }
                    }
                    else plot.Render(width, height);
                    GL.Finish();
                    int error = GL.GetError();
                    GL.ReadPixels(0, 0, width, height, pixels);
                    File.WriteAllBytes(Path.Combine(outDir, recipe.Slug + ".rgba"), pixels);
                    Console.WriteLine("gl {0}: ok{1}", recipe.Slug, error != 0 ? " (glGetError 0x" + error.ToString("X") + ")" : "");
                    if (error != 0) failures++;
                    plot.Dispose();
                }
                catch (Exception ex)
                {
                    failures++;
                    Console.WriteLine("gl {0}: EXCEPTION {1}", recipe.Slug, ex);
                }
            }
            File.WriteAllText(Path.Combine(outDir, "size.txt"), width + " " + height);
            OSMesaDestroyContext(context);
            Marshal.FreeHGlobal(buffer);
            Console.WriteLine(failures == 0 ? "GL TESTS PASSED" : "GL TESTS: " + failures + " FAILURES");
            return failures == 0 ? 0 : 1;
        }
    }
}
