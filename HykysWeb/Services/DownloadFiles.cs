using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace HykysWeb.Services;

public static class DownloadFiles
{
    private const string Compressed = ".br";

    /// <summary>
    /// Serves installers and web builds of games at /files. They live outside the repo and outside wwwroot,
    /// so a publish never overwrites them. When "name.br" lies next to "name", browsers get the compressed one.
    /// </summary>
    public static void UseDownloadFiles(this WebApplication app)
    {
        var path = app.Configuration["Files:Path"];
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            return;
        }

        var files = new PhysicalFileProvider(Path.GetFullPath(path));
        var contentTypes = new FileExtensionContentTypeProvider();
        contentTypes.Mappings[".apk"] = "application/vnd.android.package-archive";
        contentTypes.Mappings[".data"] = "application/octet-stream";
        contentTypes.Mappings[Compressed] = "application/octet-stream";

        app.UseWhen(context => context.Request.Path.StartsWithSegments("/files"), branch =>
        {
            branch.Use((context, next) =>
            {
                var request = context.Request;
                if (request.Headers.AcceptEncoding.ToString().Contains("br")
                    && request.Path.StartsWithSegments("/files", out var file)
                    && files.GetFileInfo(file).Exists
                    && files.GetFileInfo(file + Compressed).Exists)
                {
                    request.Path += Compressed;
                }

                return next(context);
            });

            branch.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = files,
                RequestPath = "/files",
                ContentTypeProvider = contentTypes,
                OnPrepareResponse = response =>
                {
                    var headers = response.Context.Response.Headers;
                    headers.Vary = "Accept-Encoding";

                    if (response.File.Name.EndsWith(Compressed))
                    {
                        var original = Path.GetFileNameWithoutExtension(response.File.Name);
                        headers.ContentEncoding = "br";
                        headers["X-Unpacked-Length"] = new FileInfo(response.File.PhysicalPath![..^Compressed.Length]).Length.ToString();
                        headers.ContentType = contentTypes.TryGetContentType(original, out var type) ? type : "application/octet-stream";
                    }

                    // Build files carry their version in the name
                    if (response.Context.Request.Path.StartsWithSegments("/files/games"))
                    {
                        headers.CacheControl = "public, max-age=2592000";
                    }
                }
            });
        });
    }
}
