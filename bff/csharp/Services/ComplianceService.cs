using WebApp.Infrastructure;

namespace WebApp.Services;

public interface IComplianceService
{
    Task<FastApiResult> ListAsync(string folder, CancellationToken ct = default);
    Task<FastApiResult> GetAsync(string folder, string filename, CancellationToken ct = default);
    Task<FastApiResult> GetKindAsync(string folder, string kind, string filename, CancellationToken ct = default);
    Task<FastApiResult> FailfastQueryAsync(string folder, string filename, CancellationToken ct = default);
    Task<FastApiResult> RetryAsync(string folder, string times, string filename, CancellationToken ct = default);
}

public sealed class ComplianceService(FastApiClient fastApi) : IComplianceService
{
    private static string Seg(string v) => Uri.EscapeDataString(v);
    private static string Base(string folder) => $"/api/{Seg(folder)}";

    public Task<FastApiResult> ListAsync(string folder, CancellationToken ct = default) =>
        fastApi.GetAsync($"{Base(folder)}/list", ct: ct);

    public Task<FastApiResult> GetAsync(string folder, string filename, CancellationToken ct = default) =>
        fastApi.GetAsync($"{Base(folder)}/{Seg(filename)}", ct: ct);

    public Task<FastApiResult> GetKindAsync(string folder, string kind, string filename, CancellationToken ct = default) =>
        fastApi.GetAsync($"{Base(folder)}/{Seg(kind)}/{Seg(filename)}", ct: ct);

    public Task<FastApiResult> FailfastQueryAsync(string folder, string filename, CancellationToken ct = default) =>
        fastApi.GetAsync($"{Base(folder)}/failfast/query/{Seg(filename)}", ct: ct);

    public Task<FastApiResult> RetryAsync(string folder, string times, string filename, CancellationToken ct = default) =>
        fastApi.GetAsync($"{Base(folder)}/retry/{Seg(times)}/{Seg(filename)}", ct: ct);
}