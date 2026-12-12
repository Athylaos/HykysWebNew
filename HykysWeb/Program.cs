using HykysWeb.Components;
using HykysWeb.Services;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<GitHubService>(client =>
{
    client.BaseAddress = new("https://api.github.com/");
    client.Timeout = TimeSpan.FromSeconds(5);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("dotnet-httpclient");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Large downloads (installers, builds) live outside the repo and outside wwwroot,
// so a publish never overwrites them. Served from Files:Path at /files.
var filesPath = app.Configuration["Files:Path"];
if (!string.IsNullOrWhiteSpace(filesPath) && Directory.Exists(filesPath))
{
    var contentTypes = new FileExtensionContentTypeProvider();
    contentTypes.Mappings[".apk"] = "application/vnd.android.package-archive";

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(Path.GetFullPath(filesPath)),
        RequestPath = "/files",
        ContentTypeProvider = contentTypes
    });
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
