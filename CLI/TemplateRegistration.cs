using System.Text.Json.Nodes;
using System.Text.Json;

using Playground.Filesystem;

using static Playground.Utility.ErrorMapper;
using static Playground.Utility.Printer;

namespace Playground.CLI;

public static class TemplateRegistration
{
    private const string DefaultCLIName = "pgen";
    private const string StorageDirectoryName = "templates";

    public static async Task RegisterTemplateAsync(string path, CancellationToken cancellationToken)
    {
        string name = await GetName(path, cancellationToken);
        if (name == "default")
        {
            Dump(("Registration", "Aborted"));
            return;
        }
        string local = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? DefaultCLIName,
            StorageDirectoryName);
        if (!CreateDirectoryOrSkip(local))
        {
            Dump(("Registration", "Aborted"));
            return;
        }

        string destPath = Path.Combine(local, Path.GetFileName(path));
        if (File.Exists(destPath))
        {
            Dump(("Registration", $"File '{Path.GetFileName(path)}' already exists in storage directory"));
            Dump(("Registration", "Aborted"));
            return;
        }
        if (!RegisterTemplate(name, destPath, local))
        {
            Dump(("Registration", "Aborted"));
            return;
        }
        if (!MoveTemplate(path, destPath))
        {
            Dump(("Registration", "Aborted"));
            return;
        }
    }

    private static bool RegisterTemplate(string name, string inStoragePath, string localPath)
    {
        TemplateStorageProcessor tsr = new TemplateStorageProcessor(localPath);
        if (!tsr.CheckStorageExists())
        {
            tsr.InitStorage();
            if (tsr.ErrorIndicator == true)
            {
                DumpAll(tsr.Errors);
                return false;
            }
        }
        tsr.AppendTemplate(name, inStoragePath);
        if (tsr.ErrorIndicator == true)
        {
            DumpAll(tsr.Errors);
            return false;
        }
        return true;
    }

    private static bool MoveTemplate(string path, string localPath)
    {
        try
        {
            File.Move(Path.GetFullPath(path), localPath);
        }
        catch (Exception ex) when (ex is IOException or FileNotFoundException or UnauthorizedAccessException)
        {
            Dump(("Template moving", $"Errors occured while moving template file: {ex.Message}"));
            return false;
        }

        return true;
    }

    private async static Task<string> GetName(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            Dump(("Registration", "Template file doesn't exists"));
            return "default";
        }
        JsonNode? root;
        try
        {
            await using FileStream stream = File.OpenRead(path);
            root = await JsonNode.ParseAsync(stream, cancellationToken: cancellationToken);
        }
        catch (JsonException ex)
        {
            Dump(("Registration", $"JSON error: {ex.Message}"));
            return "default";
        }
        string? name = root?["name"]?.GetValue<string>();
        if (name is null)
        {
            Dump(("Registration", "Cannot get template name"));
            return "default";
        }
        return name;
    }

    private static bool CreateDirectoryOrSkip(string path)
    {
        if (!Directory.Exists(path))
        {
            PrintColor("Creating template storage...\n", ConsoleColor.Green);
            try
            {
                Directory.CreateDirectory(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                PrintColor($"Failed to create template storage: {ex.Message}\n");
                return false;
            }
        }

        return true;
    }
}
