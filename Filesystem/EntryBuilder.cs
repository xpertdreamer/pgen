using Playground.Core;

namespace Playground.Filesystem;

public class EntryBuilder
{
    private readonly List<(string, string)> errors = [];

    private readonly List<TemplateFile> files;

    public EntryBuilder(List<TemplateFile> _files)
    {
        files = _files;
    }

    public BuildingResult BuildFiles(string target)
    {
        HashSet<string> labels = [];
        errors.Clear();

        foreach (TemplateFile tf in files)
        {
            var full = Path.GetFullPath(Path.Combine(target, tf.Path));
            BuildFile(full, tf.Content, labels);
        }
        if (errors.Count == 0)
        {
            return BuildingResult.Success();
        }
        CleanUp(labels);
        return BuildingResult.Fail(errors);
    }

    private void BuildFile(string target, string content, HashSet<string> labels)
    {
        try
        {
            File.WriteAllText(target, content + '\n');
            labels.Add(target);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            errors.Add(("File Creation", $"Failed to create '{target}': {ex.Message}"));
        }
    }

    private void CleanUp(HashSet<string> labels)
    {
        foreach (string created in labels)
        {
            try
            {
                File.Delete(created);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add(("Build CleanUp", $"Cannot delete file '{created}': {ex.Message}"));
            }
        }
    }
}
