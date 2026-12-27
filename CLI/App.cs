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
            new InitCommand(),
            new ReInitCommand(),
            new ListCommand(),
            new RemoveCommand(),
            new ApplyCommand(),
        };

        return await rootCommand.Parse(args).InvokeAsync();
    }
}
