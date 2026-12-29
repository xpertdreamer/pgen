using System.CommandLine;
using System.CommandLine.Parsing;

namespace Playground.CLI.Commands;

/// <summary>
/// Represents the command responsible for printing a given template structure
/// </summary>
/// <remarks>
/// The command takes a path to the template or a registered template name as an argument
/// </remarks>
public sealed class ShowCommand : Command
{
    private readonly Option<string> pathOption = new("--path", "-p")
    {
        Description = "Path to the template",
    };

    private readonly Option<string> nameOption = new("--name", "-n")
    {
        Description = "Name of the registered template",
    };

    public ShowCommand() : base("", "")
    {
        Add(pathOption);
        Add(nameOption);

        Validators.Add(result =>
        {
            var count = result.Children
                .OfType<OptionResult>().Count(r => r.Option == pathOption || r.Option == nameOption);

            if (count == 0)
            {
                result.AddError("Specify either '--path' or '--name'");
            }
            else if (count > 1)
            {
                result.AddError("Options '--path' and '--name' cannot be used together");
            }
        });

        SetAction(parseResult =>
        {

        });
    }
}
