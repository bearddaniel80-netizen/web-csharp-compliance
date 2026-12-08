using WebApp.Models;
using WebApp.Security;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;

namespace WebApp.Endpoints;

public static class MinioEndpoints
{
    public static void MapMinio(this WebApplication app)
    {
        var accessKey = ApiKeyCheck.ReadSecret("minio_app_user");
        var secretKey = ApiKeyCheck.ReadSecret("minio_app_password");
        var bucket = Environment.GetEnvironmentVariable("MINIO_BUCKET")
            ?? throw new InvalidOperationException("MINIO_BUCKET not set");

        var minio = new MinioClient()
            .WithEndpoint("minio:9000")
            .WithCredentials(accessKey, secretKey)
            .WithSSL(false)
            .Build();

        // Presigned upload URL
        app.MapPost("/api/uploads", async (UploadUrlRequest file, HttpRequest req) =>
        {
            ApiKeyCheck.VerifyInternalKey(req.Headers["x-internal-key"].FirstOrDefault());

            var extension = file.Filename.Contains('.')
                ? "." + file.Filename.Split('.').Last()
                : "";
            var objectName = $"{Guid.NewGuid()}{extension}";

            try
            {
                var url = await minio.PresignedPutObjectAsync(new PresignedPutObjectArgs()
                    .WithBucket(bucket)
                    .WithObject(objectName)
                    .WithExpiry((int)TimeSpan.FromDays(1).TotalSeconds));

                return Results.Ok(new { object_name = objectName, url });
            }
            catch (MinioException e)
            {
                Console.WriteLine(e.Message);
                return Results.Problem(detail: e.Message, statusCode: 500);
            }
        });

        // Presigned download URL
        app.MapGet("/api/downloads/{**objectName}", async (string objectName) =>
        {
            try
            {
                var url = await minio.PresignedGetObjectAsync(new PresignedGetObjectArgs()
                    .WithBucket(bucket)
                    .WithObject(objectName)
                    .WithExpiry((int)TimeSpan.FromMinutes(10).TotalSeconds));

                return Results.Ok(new { url });
            }
            catch (MinioException e)
            {
                return Results.Problem(detail: e.Message, statusCode: 500);
            }
        });
    }
}
