using Playground.Filesystem;

using static Playground.Utility.Printer;
using static Playground.Utility.ErrorMapper;

namespace Playground.CLI;

public static class TemplateInteraction
{
    public static void ListTemplates()
    {
        string local = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? StorageConstants.DefaultCLIName,
            StorageConstants.StorageDirectoryName);

        TemplateStorageProcessor tsr = new TemplateStorageProcessor(local);
        if (!tsr.ListRecords())
        {
            Abort("Listing");
            return;
        }
    }

    public static void RemoveTemplate(string name)
    {
        string local = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? StorageConstants.DefaultCLIName,
            StorageConstants.StorageDirectoryName);

        TemplateStorageProcessor tsr = new TemplateStorageProcessor(local);
        tsr.RemoveTemplate(name);
        if (tsr.Errors.Count > 0)
        {
            DumpAll(tsr.Errors);
            Abort("Removing");
            return;
        }
        PrintColor($"Done. '{name}' removed\n");
    }

    private static void Abort(string phase) => PrintColor($"{phase} Aborted\n", ConsoleColor.Red);
}
