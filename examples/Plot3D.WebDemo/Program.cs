// Plot3D on a server: every cookbook recipe as SVG, PNG or PDF, rendered on request without any window,
// GPU or System.Drawing.
//
//   GET /                                   gallery (HTML, one SVG per recipe)
//   GET /plot/{slug}.svg|png|pdf            one recipe; optional ?w=800&h=600&az=-60&el=30
//   GET /recipes                            the recipe list as JSON
//   GET /health                             "ok"
using System.Globalization;
using System.Net;
using System.Text;
using Plot3D;
using Plot3D.Examples;
using Plot3D.Skia;

var builder = WebApplication.CreateBuilder(args);
// hosts such as Render and Cloud Run pass the port to listen on in PORT
string port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port)) builder.WebHost.UseUrls("http://+:" + port);
var app = builder.Build();

app.MapGet("/health", () => "ok");

app.MapGet("/recipes", () => Cookbook.All.Select(r => new { r.Slug, r.Title, Category = r.Category.Title }));

app.MapGet("/plot/{name}", (string name, HttpRequest request) =>
{
    string extension = Path.GetExtension(name).TrimStart('.').ToLowerInvariant();
    string slug = Path.GetFileNameWithoutExtension(name);
    Recipe recipe = Cookbook.All.FirstOrDefault(r => r.Slug == slug);
    if (recipe == null) return Results.NotFound("unknown recipe: " + slug);

    int width = Clamp(Number(request, "w", 800), 100, 4000);
    int height = Clamp(Number(request, "h", 600), 100, 4000);
    Plot plot = recipe.CreatePlot();
    if (request.Query.ContainsKey("az")) plot.Camera.Azimuth = Number(request, "az", -60);
    if (request.Query.ContainsKey("el")) plot.Camera.Elevation = Number(request, "el", 30);

    switch (extension)
    {
        case "svg": return Results.Text(plot.GetSvgXml(width, height), "image/svg+xml");
        case "png": return Results.File(plot.GetPngBytes(width, height), "image/png");
        case "pdf": return Results.File(plot.GetPdfBytes(width, height), "application/pdf");
        default: return Results.BadRequest("use .svg, .png or .pdf");
    }
});

app.MapGet("/", () =>
{
    var html = new StringBuilder();
    html.Append("<!DOCTYPE html><html><head><meta charset='utf-8'><meta name='viewport' content='width=device-width'>")
        .Append("<title>Plot3D on a server</title><style>body{font-family:sans-serif;margin:2rem}")
        .Append(".grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(320px,1fr));gap:1rem}")
        .Append("figure{margin:0}img{width:100%;border:1px solid #ddd}figcaption{font-size:.9rem}</style></head><body>")
        .Append("<h1>Plot3D on a server</h1><p>Rendered on request by ASP.NET Core: SVG below, PNG and PDF on the links.</p>")
        .Append("<div class='grid'>");
    foreach (Recipe r in Cookbook.All)
    {
        string slug = WebUtility.HtmlEncode(r.Slug);
        html.AppendFormat("<figure><img loading='lazy' src='/plot/{0}.svg?w=640&h=480' alt='{1}'>", slug, WebUtility.HtmlEncode(r.Title))
            .AppendFormat("<figcaption>{0} — <a href='/plot/{1}.png'>PNG</a> · <a href='/plot/{1}.pdf'>PDF</a></figcaption></figure>",
                          WebUtility.HtmlEncode(r.Title), slug);
    }
    html.Append("</div></body></html>");
    return Results.Content(html.ToString(), "text/html; charset=utf-8");
});

app.Run();

static float Number(HttpRequest request, string key, float fallback)
{
    float value;
    return float.TryParse(request.Query[key], NumberStyles.Float, CultureInfo.InvariantCulture, out value) ? value : fallback;
}

static int Clamp(float value, int min, int max) { return (int)Math.Max(min, Math.Min(max, value)); }
