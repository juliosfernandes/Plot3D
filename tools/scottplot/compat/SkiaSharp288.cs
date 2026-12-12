// Stand-ins for SkiaSharp 3 APIs that ScottPlot uses, so its sources compile against SkiaSharp 2.88
// (the SkiaSharp version of Plot3D.Skia). Compiled only into the SkiaSharp 2.88 build of tools/scottplot.
// The types are public because ScottPlot exposes Paint.SKSamplingOptions.
// Image sampling maps onto SKPaint.FilterQuality, which is what SkiaSharp 2.88 offers.

namespace SkiaSharp
{
    public enum SKFilterMode { Nearest = 0, Linear = 1 }

    public enum SKMipmapMode { None = 0, Nearest = 1, Linear = 2 }

    public readonly struct SKCubicResampler
    {
        public readonly float B;
        public readonly float C;

        public SKCubicResampler(float b, float c)
        {
            B = b;
            C = c;
        }

        public static SKCubicResampler Mitchell => new SKCubicResampler(1f / 3, 1f / 3);
        public static SKCubicResampler CatmullRom => new SKCubicResampler(0, 0.5f);
    }

    public readonly struct SKSamplingOptions
    {
        public readonly SKFilterMode Filter;
        public readonly SKMipmapMode Mipmap;
        public readonly bool UseCubic;
        public readonly SKCubicResampler Cubic;

        public SKSamplingOptions(SKFilterMode filter, SKMipmapMode mipmap)
        {
            Filter = filter;
            Mipmap = mipmap;
            UseCubic = false;
            Cubic = default;
        }

        public SKSamplingOptions(SKFilterMode filter) : this(filter, SKMipmapMode.None) { }

        public SKSamplingOptions(SKCubicResampler resampler)
        {
            Filter = SKFilterMode.Linear;
            Mipmap = SKMipmapMode.None;
            UseCubic = true;
            Cubic = resampler;
        }

        public static SKSamplingOptions Default => new SKSamplingOptions(SKFilterMode.Nearest, SKMipmapMode.None);

        public SKFilterQuality ToFilterQuality()
        {
            if (UseCubic) return SKFilterQuality.High;
            if (Filter == SKFilterMode.Nearest) return SKFilterQuality.None;
            return Mipmap == SKMipmapMode.None ? SKFilterQuality.Low : SKFilterQuality.Medium;
        }
    }

    public static class SkiaSharp3Compat
    {
        public static void DrawImage(this SKCanvas canvas, SKImage image, SKRect dest, SKSamplingOptions sampling, SKPaint? paint)
        {
            using (var p = paint is null ? new SKPaint() : paint.Clone())
            {
                p.FilterQuality = sampling.ToFilterQuality();
                canvas.DrawImage(image, dest, p);
            }
        }

        public static void DrawImage(this SKCanvas canvas, SKImage image, SKRect source, SKRect dest, SKSamplingOptions sampling, SKPaint? paint)
        {
            using (var p = paint is null ? new SKPaint() : paint.Clone())
            {
                p.FilterQuality = sampling.ToFilterQuality();
                canvas.DrawImage(image, source, dest, p);
            }
        }
    }
}
