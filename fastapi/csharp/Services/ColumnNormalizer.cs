using System.Text.Json;
using System.Text.Json.Nodes;

namespace WebApp.Services;

public class ColumnNormalizer
{
    private static string GetDataType(JsonNode? value) =>
        value is JsonValue v
            ? v.GetValueKind() switch
            {
                JsonValueKind.True or JsonValueKind.False => "boolean",
                JsonValueKind.Number => "number",
                JsonValueKind.String => "string",
                _ => "unknown"
            }
            : "unknown";

    // Python str.title(): upper-case the first letter after any non-letter, lower-case the rest
    private static string Title(string s)
    {
        var chars = s.ToCharArray();
        var startOfWord = true;
        for (var i = 0; i < chars.Length; i++)
        {
            if (char.IsLetter(chars[i]))
            {
                chars[i] = startOfWord ? char.ToUpperInvariant(chars[i]) : char.ToLowerInvariant(chars[i]);
                startOfWord = false;
            }
            else
            {
                startOfWord = true;
            }
        }
        return new string(chars);
    }

    private static JsonArray GetUniqueColumns(JsonObject response, string keyField)
    {
        var columns = new JsonArray();
        JsonObject? source = response[keyField] switch
        {
            JsonArray arr => arr.Count > 0 ? arr[0] as JsonObject : null,
            JsonObject obj => obj,
            _ => null
        };

        if (source is null) return columns;

        foreach (var (key, value) in source)
        {
            columns.Add(new JsonObject
            {
                ["key"] = key,
                ["label"] = Title(key),
                ["type"] = GetDataType(value)
            });
        }
        return columns;
    }

    public void CollectColumnName(JsonObject response, string keyField)
    {
        response[$"{keyField}_columns"] = GetUniqueColumns(response, keyField);
    }
}
