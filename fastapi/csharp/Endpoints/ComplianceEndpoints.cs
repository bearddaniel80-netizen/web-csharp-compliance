using WebApp.Security;
using WebApp.Services;

namespace WebApp.Endpoints;

public static class ComplianceEndpoints
{
    private const string KeyHeader = "x-internal-key";

    public static void MapComplianceApi(this WebApplication app, string folder, ProcessRequest process)
    {
        var g = app.MapGroup($"/api/{folder}");

        string[] Cmd(string filename, params string[] extra) =>
            new[] { "compliance", folder, "run", filename }.Concat(extra).ToArray();

        static void Auth(HttpRequest r) => ApiKeyCheck.VerifyInternalKey(r.Headers[KeyHeader].FirstOrDefault());

        g.MapGet("/list", async (HttpRequest req) =>
        {
            Auth(req);
            var results = await process.RunQuery(new[] { "compliance", folder, "list" });
            var clean = results.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToList();
            return Results.Ok(new { result = clean });
        });

        // ---------- Format ----------

        g.MapGet("/github/{filename}", async (string filename, ILogger<Program> logger, HttpRequest req) =>
        {
            Auth(req);
            logger.LogInformation("Fetching data");
            return Results.Content(await process.RenderGithub(Cmd(filename, "--format", "github")), "text/html");
        });

        g.MapGet("/html/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Content(await process.RenderHtml(Cmd(filename, "--format", "html")), "text/html");
        });

        g.MapGet("/markdown/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Content(await process.RenderMarkdown(Cmd(filename, "--format", "md")), "text/html");
        });

        g.MapGet("/pdf/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Content(await process.RenderPdf(Cmd(filename, "--format", "pdf")), "text/html");
        });

        // ---------- Features ----------

        g.MapGet("/cache/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            await process.RunQuery(Cmd(filename));
            return Results.Json(await process.RenderJson(Cmd(filename, "--cache", "--format", "json")));
        });

        g.MapGet("/failfast/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Json(await process.RenderJson(Cmd(filename, "--fail-fast", "--format", "json")));
        });

        g.MapGet("/failfast/query/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Json(await process.RenderJson(Cmd(filename, "--fail-fast-query", "--format", "json")));
        });

        g.MapGet("/profile/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Json(await process.RenderJson(Cmd(filename, "--profile", "--format", "json")));
        });

        g.MapGet("/retry/{times}/{filename}", async (string times, string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Json(await process.RenderJson(Cmd(filename, "--retry", times, "--format", "json")));
        });

        g.MapGet("/{filename}", async (string filename, HttpRequest req) =>
        {
            Auth(req);
            return Results.Json(await process.RenderJson(Cmd(filename, "--format", "json")));
        });
    }
}
