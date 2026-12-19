using System.CommandLine;

namespace Playground.CLI.Commands;

public sealed class RemoveCommand : Command
{
    private readonly Argument<string> nameArgument = new("tempalate-name")
    {
        Description = "Name of a template to remove"
    };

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
