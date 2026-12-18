using Playground.Filesystem;

using static Playground.Utility.Printer;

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

    private static void Abort(string phase) => PrintColor($"{phase} Aborted\n", ConsoleColor.Red);
}
