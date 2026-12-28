using System.CommandLine;
using Playground.CLI.Commands;

namespace Playground.CLI;

/// <summary>
/// Configures and runs the CLI for the template engine.
/// </summary>
/// <remarks>
/// Registers a <see cref="RootCommand"/> with the following subcommands:
/// <see cref="ProcessCommand"/>, <see cref="InitCommand"/>, <see cref="ReInitCommand"/>,
/// <see cref="ListCommand"/>, <see cref="RemoveCommand"/>, and <see cref="ApplyCommand"/>.
/// </remarks>
public static class App
{
    /// <summary>
    /// Takes command-line arguments from entry point and invokes the matched command asynchronously.
    /// </summary>
    /// <param name="args">
    /// Command-line arguments passed to the application.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains
    /// the process exit code: <c>0</c> on success, or a non-zero value on failure.
    /// </returns>
    public static async Task<int> RunAsync(string[] args)
    {
        var rootCommand = new RootCommand("A simple template engine")
        {
            new ProcessCommand(),
            new InitCommand(),
            new ReInitCommand(),
            new ListCommand(),
            new RemoveCommand(),
            new ApplyCommand(),
        };

        return await rootCommand.Parse(args).InvokeAsync();
    }
}
