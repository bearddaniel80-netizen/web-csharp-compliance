using WebApp.Endpoints;
using WebApp.Security;
using WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins("http://localhost:4000")
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials()));

var app = builder.Build();

app.UseCors();

// 403 {"detail":"Forbidden"} like FastAPI's HTTPException
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (ForbiddenException)
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        await ctx.Response.WriteAsJsonAsync(new { detail = "Forbidden" });
    }
});

var process = new ProcessRequest();
app.Logger.LogInformation("Starting on {Urls}", string.Join(", ", app.Urls));
app.MapMinio();
app.MapComplianceApi("manifest", process);
app.MapComplianceApi("suite", process);
app.MapComplianceApi("tag", process);

app.MapGet("/health", () => new { status = "ok" });

app.MapGet("/api/data", (HttpRequest req) =>
{
    ApiKeyCheck.VerifyInternalKey(req.Headers["x-internal-key"].FirstOrDefault());
    return new { message = "Hello from ASP.NET" };
});

app.MapGet("/api/index", async (HttpRequest req) =>
{
    ApiKeyCheck.VerifyInternalKey(req.Headers["x-internal-key"].FirstOrDefault());
    await process.ConvertReadme();
    return Results.Content(await process.ReadReadmeHtml(), "text/html");
});

app.Run();
