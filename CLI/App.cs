using System.CommandLine;
using Playground.CLI.Commands;

namespace Playground.CLI;

public static class App
{
    public static async Task<int> RunAsync(string[] args)
    {
        var rootCommand = new RootCommand("A simple template engine")
        {
            new ProcessCommand(),
        };

        return await rootCommand.Parse(args).InvokeAsync();
    }
}
