using System.CommandLine;

namespace Playground.CLI.Commands;

/// <summary>
/// Represents the command responsible for applying a template to passed directory.
/// </summary>
/// <remarks>
/// The command accepts a template name registered into persistent storage and
/// an optional directory path. If no optional arguments specified the current directory
/// is used.
/// </remarks>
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

    /// <summary>
    /// Initializes a new instances of this class.
    /// </summary>
    /// <remarks>
    /// As defined in the <see href="https://learn.microsoft.com/en-us/dotnet/standard/commandline/"/>
    /// registers the template name argument with optional argument and configures the action that applies
    /// the specified template.
    /// </remarks>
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
