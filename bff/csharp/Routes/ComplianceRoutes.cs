using WebApp.Services;

namespace WebApp.Routes;

public static class ComplianceRoutes
{
    // app.MapComplianceRoutes("manifest"); app.MapComplianceRoutes("suite"); app.MapComplianceRoutes("tag");
    public static IEndpointRouteBuilder MapComplianceRoutes(this IEndpointRouteBuilder app, string folder)
    {
        var group = app.MapGroup($"/api/{folder}");

        group.MapGet("/list", async (IComplianceService svc, CancellationToken ct) =>
            (await svc.ListAsync(folder, ct)).ToHttpResult());

        group.MapGet("/{filename}", async (string filename, IComplianceService svc, CancellationToken ct) =>
            (await svc.GetAsync(folder, filename, ct)).ToHttpResult());

        group.MapGet("/{kind}/{filename}", async (string kind, string filename, IComplianceService svc, CancellationToken ct) =>
            (await svc.GetKindAsync(folder, kind, filename, ct)).ToHttpResult());

        group.MapGet("/failfast/query/{filename}", async (string filename, IComplianceService svc, CancellationToken ct) =>
            (await svc.FailfastQueryAsync(folder, filename, ct)).ToHttpResult());

        group.MapGet("/retry/{times}/{filename}", async (string times, string filename, IComplianceService svc, CancellationToken ct) =>
            (await svc.RetryAsync(folder, times, filename, ct)).ToHttpResult());

        return app;
    }
}