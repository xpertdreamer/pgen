using Playground.Filesystem;
using static Playground.Utility.Printer;

using System.CommandLine;

namespace Playground.CLI.Commands;

/// <summary>
/// Represents the command responsible for reinitializating the current storage.
/// </summary>
/// <remarks>
/// The command doesn't require any arguments.
/// </remarks>
public sealed class ReInitCommand : Command
{
    /// <summary>
    /// Initializes a new instance of this class.
    /// </summary>
    /// <remarks>
    /// The command action is responsible for retrieving the local path.
    /// This path is required by <see cref="TemplateStorageProcessor"/>.
    /// The storage processor is designed to work across different operating systems.
    /// </remarks>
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
