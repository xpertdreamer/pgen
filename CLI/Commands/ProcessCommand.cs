using System.CommandLine;

namespace Playground.CLI.Commands;

/// <summary>
/// Represents the command responsible for processing a template by path without registration.
/// </summary>
/// <remarks>
/// The command accepts a template path and an optional directory path.
/// If no optional arguments specified the current directory is used.
/// </remarks>
public sealed class ProcessCommand : Command
{
    private readonly Argument<string> templateArgument = new("template")
    {
        Description = "Path to the template to process immediately without registration"
    };

    private readonly Option<string> targetOption = new("--target", "-t")
    {
        Description = "Target directory where the template will be generated",
        DefaultValueFactory = _ => "."
    };

    /// <summary>
    /// Initializes a new instances of this class.
    /// </summary>
    /// <remarks>
    /// As defined in the <see href="https://learn.microsoft.com/en-us/dotnet/standard/commandline/"/>
    /// registers the template name argument with optional argument and configures the action that process
    /// the specified template.
    /// </remarks>
    public ProcessCommand() : base("process", "Process a template immediately from the specified path")
    {
        Add(templateArgument);
        Add(targetOption);

        SetAction(async (parseResult, cancellationToken) =>
        {
            string templatePath = parseResult.GetValue(templateArgument)!;
            string targetPath = parseResult.GetValue(targetOption)!;

            await TemplateProcessor.ProcessFromPathASync(templatePath, targetPath, cancellationToken);
        });
    }
}
