using Playground.Core;
using Playground.Filesystem;

using static Playground.Utility.Printer;
using static Playground.Utility.ErrorMapper;

namespace Playground.CLI;

public static class TemplateProcessor
{
    public static async Task ProcessFromPathASync(string path, string target, CancellationToken camcellationToken = default)
    {
        Template? template = TemplateLoader.Load(path) ?? Template.Default;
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
        var buildResult = dirBuilder.BuildTree(target);
        if (buildResult.Errors.Count > 0)
        {
            DumpAll(buildResult.Errors);
            return;
        }

        EntryBuilder entryBuilder = new EntryBuilder(template.Files);
        buildResult = await entryBuilder.BuildFilesAsync(target);
        if (buildResult.Errors.Count > 0)
        {
            DumpAll(buildResult.Errors);
            return;
        }

        PrintTree(target);
    }

    public static async Task ApplyTemplateAsync(string name, string targetPath, CancellationToken cancellationToken = default)
    {
        string local = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? StorageConstants.DefaultCLIName,
            StorageConstants.StorageDirectoryName
        );

        TemplateStorageProcessor tsr = new TemplateStorageProcessor(local);
        string path = tsr.GetTemplatePath(name)!;
        if (tsr.ErrorIndicator is true)
        {
            DumpAll(tsr.Errors);
            return;
        }

        Template? template = TemplateLoader.Load(path) ?? Template.Default;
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
        var buildResult = dirBuilder.BuildTree(targetPath);
        if (buildResult.Errors.Count > 0)
        {
            DumpAll(buildResult.Errors);
            return;
        }

        EntryBuilder entryBuilder = new EntryBuilder(template.Files);
        buildResult = await entryBuilder.BuildFilesAsync(targetPath);
        if (buildResult.Errors.Count > 0)
        {
            DumpAll(buildResult.Errors);
            return;
        }

        PrintTree(targetPath);
    }
}
