using Playground.Core;
using Playground.Filesystem;

using static Playground.Utility.Printer;
using static Playground.Utility.ErrorMapper;

using System.CommandLine;

// TODO: command to change template name in current session
class Pg
{
    public static int Main(string[] args)
    {
        if (args.Length < 1) {
            Console.WriteLine("Usage: playground -t <template-path>");
        }
        var templateOption = new Option<string>("--template", "-t")
        {
            Description = "Specify the path to the template",
            DefaultValueFactory = _ => "empty"
        };
        var rootCommand = new RootCommand("A simple template engine")
        {
            templateOption
        };

        rootCommand.SetAction(parseResult =>
        {
            string path = parseResult.GetValue(templateOption) ?? "empty";
            GetTemplate(path);
        });

        return rootCommand.Parse(args).Invoke();
    }

    private static void GetTemplate(string name) {
        Template? template = TemplateLoader.Load(name) ?? Template.Default;
        if (template == Template.Default) {
            Console.WriteLine("not found");
            return;
        }
        TemplateValidator validator = new TemplateValidator();
        var result = validator.TryValidate(template);
        if (result.Errors.Count > 0)
        {
            DumpAll(result.Errors);
            return;
        }
        DirectoryBuilder dirBuilder = new DirectoryBuilder(template.Directories);
        // TODO: parameter with path
        var buildResult = dirBuilder.BuildTree("./baba");
        if (buildResult.Errors.Count > 0)
        {
            DumpAll(buildResult.Errors);
            return;
        }
        EntryBuilder entryBuilder = new EntryBuilder(template.Files);
        buildResult = entryBuilder.BuildFiles("./baba");
        if (buildResult.Errors.Count > 0)
        {
            DumpAll(buildResult.Errors);
            return;
        }
        PrintTree("./baba");
    }
}
