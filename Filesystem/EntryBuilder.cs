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

    public async Task<BuildingResult> BuildFilesAsync(string target, CancellationToken cancallationToken = default)
    {
        HashSet<string> labels = [];
        errors.Clear();

        try
        {
            foreach (TemplateFile tf in files)
            {
                var full = Path.GetFullPath(Path.Combine(target, tf.Path));
                await BuildFileAsync(full, tf.Content, labels, cancallationToken);
            }
        }
        catch (OperationCanceledException ex)
        {
            errors.Add(("Building Files", $"Operation cancelled: {ex.Message}"));
            CleanUp(labels);
            return BuildingResult.Fail(errors);
        }
        if (errors.Count == 0)
        {
            return BuildingResult.Success();
        }
        CleanUp(labels);
        return BuildingResult.Fail(errors);
    }

    private async Task BuildFileAsync(string target, string content, HashSet<string> labels, CancellationToken cancellationToken)
    {
        try
        {
            await File.WriteAllTextAsync(target, content + '\n', cancellationToken);
            labels.Add(target);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            if (File.Exists(target))
            {
                labels.Add(target);
            }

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
