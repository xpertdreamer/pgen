using Playground.Filesystem;
using Playground.Core;

using static Playground.Utility.ErrorMapper;
using static Playground.Utility.Printer;

namespace Playground.CLI;

public static class TemplateRegistration
{
    public static async Task RegisterTemplateAsync(string path, CancellationToken cancellationToken)
    {
        PrintColor("Reading template...\n", ConsoleColor.Yellow);
        Template? template = TemplateLoader.Load(path) ?? Template.Default;
        if (template == Template.Default)
        {
            Abort();
            return;
        }

        PrintColor("Validating template...", ConsoleColor.Yellow);
        TemplateValidator validator = new TemplateValidator();
        var validationResult = validator.TryValidate(template);
        if (validationResult.Errors.Count > 0)
        {
            Abort();
            DumpAll(validationResult.Errors);
            return;
        }

        PrintColor("Preparing storage directory...\n", ConsoleColor.Yellow);
        string local = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? StorageConstants.DefaultCLIName,
            StorageConstants.StorageDirectoryName);
        if (!CreateDirectoryOrSkip(local))
        {
            Abort();
            return;
        }

        string destPath = Path.Combine(local, Path.GetFileName(path));
        if (File.Exists(destPath))
        {
            PrintColor($"File {Path.GetFileName(path)} already exists\n", ConsoleColor.Red);
            Abort();
            return;
        }

        PrintColor("Moving template file...\n", ConsoleColor.Yellow);
        if (!MoveTemplate(path, destPath))
        {
            Abort();
            return;
        }

        PrintColor("Registering in storage index...\n", ConsoleColor.Yellow);
        if (!RegisterTemplate(name, destPath, local))
        {
            File.Delete(destPath);
            Abort();
            return;
        }

        PrintColor("Template successfully registered!\n", ConsoleColor.Green);
    }

    private static void Abort() => PrintColor("Registration Aborted\n", ConsoleColor.Red);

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
            File.Copy(Path.GetFullPath(path), localPath);
        }
        catch (Exception ex) when (ex is IOException or FileNotFoundException or UnauthorizedAccessException)
        {
            Dump(("Template moving", $"Errors occured while moving template file: {ex.Message}"));
            return false;
        }

        return true;
    }

    private static async Task<string?> GetName(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            Dump(("Registration", "Template file doesn't exists"));
            return null;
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
            return null;
        }
        string? name = root?["name"]?.GetValue<string>();
        if (name is null)
        {
            Dump(("Registration", "Cannot get template name"));
            return null;
        }
        return name;
    }

    private static bool CreateDirectoryOrSkip(string path)
    {
        if (!Directory.Exists(path))
        {
            try
            {
                Directory.CreateDirectory(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                PrintColor($"Failed to create template storage: {ex.Message}\n", ConsoleColor.Red);
                return false;
            }
        }
        return true;
    }
}
