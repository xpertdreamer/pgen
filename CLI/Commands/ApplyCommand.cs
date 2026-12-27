using System.CommandLine;

namespace Playground.CLI.Commands;

public sealed class ApplyCommand : Command
{
    private readonly Argument<string> templateArgument = new("template-name")
    {
        Description = "The name of the template to apply",
    };

    private readonly Option<string> targetOption = new("--target", "-t")
    {
        Description = "Target directory where the template will be generated",
        DefaultValueFactory = _ => "."
    };

    public ApplyCommand() : base("apply", "Execute template by name")
    {
        Add(templateArgument);
        Add(targetOption);

        SetAction(async (parseResult, cancellationToken) =>
        {
            string templateName = parseResult.GetValue(templateArgument)!;
            string targetPath = parseResult.GetValue(targetOption)!;

            await TemplateProcessor.ApplyTemplateAsync(templateName, targetPath, cancellationToken);
        });
    }
}
