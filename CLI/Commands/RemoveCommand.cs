using System.CommandLine;

namespace Playground.CLI.Commands;

/// <summary>
/// Represents the command responsible for removing a template from the storage.
/// </summary>
/// <remarks>
/// The command accepts a template name registered into persistent storage.
/// </remarks>
public sealed class RemoveCommand : Command
{
    private readonly Argument<string> nameArgument = new("tempalate-name")
    {
        Description = "Name of a template to remove"
    };

    /// <summary>
    /// Initializes a new instances of this class.
    /// </summary>
    /// <remarks>
    /// As defined in the <see href="https://learn.microsoft.com/en-us/dotnet/standard/commandline/"/>
    /// registers the template name argument with optional argument and configures the action.
    /// </remarks>
    public RemoveCommand() : base("remove", "Remove template from the storage by name")
    {
        Add(nameArgument);

        SetAction(parseResult =>
        {
            string templateName = parseResult.GetValue(nameArgument)!;
            TemplateInteraction.RemoveTemplate(templateName);
        });
    }
}
