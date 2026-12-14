using Playground.Filesystem;
using static Playground.Utility.Printer;

using System.CommandLine;

namespace Playground.CLI.Commands;

public sealed class ReInitCommand : Command
{
    public ReInitCommand() : base("reinit", "Delete old and create new storage")
    {
        SetAction(_ =>
        {
            string local = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? StorageConstants.DefaultCLIName,
                StorageConstants.StorageDirectoryName);

            var tsr = new TemplateStorageProcessor(local);
            tsr.InitStorage();
            PrintColor("Storage Reinitialized\n", ConsoleColor.Green);
        });
    }
}
