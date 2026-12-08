using WebApp.Infrastructure;

namespace WebApp.Routes;

public static class ResultExtensions
{
    /// <summary>Relays a FastAPI response (status, body and Content-Type) to the caller.</summary>
    public static IResult ToHttpResult(this FastApiResult result) =>
        Results.Text(
            result.Body,
            result.ContentType ?? "text/plain; charset=utf-8",
            contentEncoding: null,
            statusCode: result.Status);
}