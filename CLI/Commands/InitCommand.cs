using System.CommandLine;

namespace Playground.CLI.Commands;

public sealed class InitCommand : Command
{
    private readonly Argument<string> templateArgument = new("template")
    {
        Description = "Path to the template to file",
    };

    public InitCommand() : base("init", "Register a template to execute by name")
    {
        Add(templateArgument);

        SetAction(async (parseResult, cancellationToken) =>
        {
            string templatePath = parseResult.GetValue(templateArgument)!;
            await TemplateRegistration.RegisterTemplateAsync(templatePath, cancellationToken);
        });
    }
}
