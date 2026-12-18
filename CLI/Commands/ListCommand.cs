using System.CommandLine;

namespace Playground.CLI.Commands;

public sealed class ListCommand : Command
{
    public ListCommand() : base("list", "Prints all registered commands to the terminal")
    {
        SetAction(_ => TemplateInteraction.ListTemplates());
    }
}
