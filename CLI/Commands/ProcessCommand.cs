using System.CommandLine;

namespace Playground.CLI.Commands;

public sealed class ProcessCommand : Command
{
    private readonly Argument<string> templateArgument = new("template")
    {
        Description = "Path to the template to process immediately without registration"
    };

    private readonly Argument<string> targetArgument = new("target")
    {
        Description = "Target directory where the template will be generated",
        DefaultValueFactory = _ => "."
    };

    public ProcessCommand() : base("process", "Process a template immediately from the specified path")
    {
        Add(templateArgument);
        Add(targetArgument);

        SetAction(async (parseResult, cancellationToken) =>
        {
            string templatePath = parseResult.GetValue(templateArgument)!;
            string targetPath = parseResult.GetValue(targetArgument)!;

            await TemplateProcessor.ProcessFromPathASync(templatePath, targetPath, cancellationToken);
        });
    }
}
