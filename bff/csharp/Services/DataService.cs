using WebApp.Infrastructure;

namespace WebApp.Services;

public interface IDataService
{
    Task<FastApiResult> GetHealthAsync(CancellationToken ct = default);
    Task<FastApiResult> GetDataAsync(CancellationToken ct = default);
    Task<FastApiResult> GetIndexAsync(CancellationToken ct = default);
}

public sealed class DataService(FastApiClient fastApi) : IDataService
{
    public Task<FastApiResult> GetHealthAsync(CancellationToken ct = default) =>
        fastApi.GetAsync("/health", ct: ct);

    public Task<FastApiResult> GetDataAsync(CancellationToken ct = default) =>
        fastApi.GetAsync("/api/data", ct: ct);

    public Task<FastApiResult> GetIndexAsync(CancellationToken ct = default) =>
        fastApi.GetAsync("/api/index", ct: ct);
}
