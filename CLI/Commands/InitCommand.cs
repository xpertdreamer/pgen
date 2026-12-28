using System.CommandLine;

namespace Playground.CLI.Commands;

/// <summary>
/// Represents the command responsible for registering a template into application storage.
/// </summary>
/// <remarks>
/// The command accepts a path to the template.
/// </remarks>
public sealed class InitCommand : Command
{
    private readonly Argument<string> templateArgument = new("template")
    {
        Description = "Path to the template to file",
    };

    /// <summary>
    /// Initializes a new instances of this class.
    /// </summary>
    /// <remarks>
    /// As defined in the <see href="https://learn.microsoft.com/en-us/dotnet/standard/commandline/"/>
    /// registers the template path argument and configures the action that registers
    /// the specified template.
    /// </remarks>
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
