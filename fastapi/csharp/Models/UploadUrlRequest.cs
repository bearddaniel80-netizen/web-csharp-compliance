using System.Text.Json.Serialization;

namespace WebApp.Models;

public record UploadUrlRequest(
    [property: JsonPropertyName("content_type")] string ContentType,
    [property: JsonPropertyName("filename")] string Filename);

public record FileList(string Name);
