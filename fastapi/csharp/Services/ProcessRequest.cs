using System.Diagnostics;
using System.Text.Json.Nodes;

namespace WebApp.Services;

public class ProcessRequest
{
    private static string Cwd(string file) => Path.Combine(Directory.GetCurrentDirectory(), file);

    private Task RunMarkdownConversion(string input, string output) =>
        RunQuery(new[] { "pandoc", "-f", "markdown-yaml_metadata_block", input, "-o", output });

    public async Task<string> RunQuery(IReadOnlyList<string> command)
    {
        try
        {
            var psi = new ProcessStartInfo(command[0])
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            // ArgumentList avoids shell parsing, same as subprocess.run(list)
            foreach (var arg in command.Skip(1)) psi.ArgumentList.Add(arg);

            using var proc = Process.Start(psi)!;
            var stdout = proc.StandardOutput.ReadToEndAsync();
            var stderr = proc.StandardError.ReadToEndAsync(); // drain to avoid deadlock
            await proc.WaitForExitAsync();

            var err = await stderr;
            if (proc.ExitCode != 0 || err.Length > 0)
                Console.Error.WriteLine($"[RunQuery] exit={proc.ExitCode} cmd={string.Join(" ", command)}\n{err}");

            return await stdout;
        }
        catch (Exception e)
        {
            // Previously swallowed silently; now logged (e.g. binary not on PATH).
            Console.Error.WriteLine($"[RunQuery] failed to run: {string.Join(" ", command)}\n{e}");
            return string.Join(" ", command);
        }
    }

    // Throws a descriptive error instead of a bare FileNotFoundException.
    private static async Task<string> ReadOutputAsync(string path, IReadOnlyList<string> command)
    {
        if (!File.Exists(path))
        {
            var dir = Path.GetDirectoryName(path)!;
            var files = string.Join(", ", Directory.EnumerateFileSystemEntries(dir).Select(Path.GetFileName));
            throw new FileNotFoundException(
                $"Expected output not found: {path}. Command: {string.Join(" ", command)}. Files in {dir}: {files}");
        }
        return await File.ReadAllTextAsync(path);
    }

    public async Task<JsonObject> RenderJson(IReadOnlyList<string> command)
    {
        var normalizer = new ColumnNormalizer();
        await RunQuery(command);

        var text = await ReadOutputAsync(Cwd("report.json"), command);
        var response = JsonNode.Parse(text)!.AsObject();

        normalizer.CollectColumnName(response, "summary");
        normalizer.CollectColumnName(response, "results");
        if (response["query_performance"] is JsonNode qp && HasItems(qp))
            normalizer.CollectColumnName(response, "query_performance");
        if (response["failures"] is JsonNode f && HasItems(f))
            normalizer.CollectColumnName(response, "failures");

        return response;
    }

    private static bool HasItems(JsonNode node) => node switch
    {
        JsonArray a => a.Count > 0,
        JsonObject o => o.Count > 0,
        _ => false
    };

    public Task<string> RenderGithub(IReadOnlyList<string> command) =>
        RenderMarkdownFile(command, "github-report");

    public Task<string> RenderMarkdown(IReadOnlyList<string> command) =>
        RenderMarkdownFile(command, "report");

    private async Task<string> RenderMarkdownFile(IReadOnlyList<string> command, string filename)
    {
        var input = Cwd($"{filename}.md");
        var output = Cwd($"{filename}.html");
        await RunQuery(command);
        await ReadOutputAsync(input, command); // fail early with a clear message
        await RunMarkdownConversion(input, output);
        return await ReadOutputAsync(output, command);
    }

    public async Task<string> RenderHtml(IReadOnlyList<string> command)
    {
        await RunQuery(command);
        return await ReadOutputAsync(Cwd("index.html"), command);
    }

    public async Task<string> RenderPdf(IReadOnlyList<string> command)
    {
        var input = Cwd("report.pdf");
        var output = Cwd("report.html");
        await RunQuery(command);
        await ReadOutputAsync(input, command);
        await RunQuery(new[] { "pdftohtml", input, output });
        return await ReadOutputAsync(output, command);
    }

    public Task ConvertReadme() => RunMarkdownConversion(Cwd("README.md"), Cwd("README.html"));

    public Task<string> ReadReadmeHtml() => File.ReadAllTextAsync(Cwd("README.html"));
}