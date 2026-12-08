namespace WebApp.Security;

public static class ApiKeyCheck
{
    public static string ReadSecret(string name)
    {
        var path = $"/run/secrets/{name}";
        if (File.Exists(path))
            return File.ReadAllText(path).Trim();

        // Useful for local development outside Docker
        return Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException($"Missing secret or env var: {name}");
    }

    private static readonly string InternalApiKey = ReadSecret("fastapi_internal_key");

    public static void VerifyInternalKey(string? key)
    {
        if (key != InternalApiKey)
            throw new ForbiddenException();
    }
}

public class ForbiddenException : Exception { }
