using System.CommandLine;

namespace Playground.CLI.Commands;

/// <summary>
/// Represents the command responsible for listing registered templates in the terminal.
/// </summary>
/// <remarks>
/// The command doesn't require any arguments.
/// </remarks>
public sealed class ListCommand : Command
{
    /// <summary>
    /// Initializes a new instances of this class and sets the action.
    /// </summary>
    public ListCommand() : base("list", "Prints all registered commands to the terminal")
    {
        SetAction(_ => TemplateInteraction.ListTemplates());
    }
}
