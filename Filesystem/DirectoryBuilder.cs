namespace Playground.Filesystem;

class DirectoryBuilder
{
    private readonly List<string> directories;

    private readonly List<(string, string)> errors = [];

    public DirectoryBuilder(List<string> dirs)
    {
        directories = dirs;
    }

    public BuildingResult BuildTree(string target)
    {
        HashSet<string> labels = new HashSet<string>(OperatingSystem.IsLinux()
                                                     ? StringComparer.Ordinal
                                                     : StringComparer.OrdinalIgnoreCase);
        errors.Clear();
        foreach (var d in directories)
        {
            var full = Path.GetFullPath(Path.Combine(target, d));
            if (Directory.Exists(full))
            {
                errors.Add(("Root Check", $"Directory '{full}' already exists"));
                labels.Add(full);
                continue;
            }
            try
            {
                Directory.CreateDirectory(full);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add(("Directory Creation", $"Failed to create '{d}': {ex.Message}"));
            }
        }
        if (errors.Count == 0)
        {
            return BuildingResult.Success();
        }
        CleanUp(target, labels);
        return BuildingResult.Fail(errors);
    }

    private void CleanUp(string target, HashSet<string> labels)
    {
        foreach (var d in directories.AsEnumerable().Reverse())
        {
            var full = Path.GetFullPath(Path.Combine(target, d));
            if (labels.Contains(full)) continue;
            if (!Directory.Exists(full)) continue;
            try
            {
                Directory.Delete(full, true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add(("Build CleanUp", $"Cannot delete directory '{d}': {ex.Message}"));
            }
        }
    }
}
