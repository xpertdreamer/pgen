namespace Playground.Core;

class TemplateValidator
{
    private readonly List<(string, string)> Errors = [];

    private bool IsPathWithin(string path)
    {
        return true;
    }

    // TODO: path traversal security (within directory)
    private void ValidateDirectories(List<string>? dirs)
    {
        // handle template null pointer
        if (dirs is null) return;
        // check if we have directories in template
        if (dirs.Count == 0) return;
        foreach (var d in dirs)
        {
            if (string.IsNullOrWhiteSpace(d))
                Errors.Add(("Directories Validation", "Path cannot be empty"));
        }
    }

    private void ValidateFiles(List<TemplateFile>? files, List<string>? dirs)
    {
        if (files is null || files.Count == 0) return;
        var normalized = dirs?.Where(d => !string.IsNullOrWhiteSpace(d))
            .Select(d => d.Replace('\\', '/').Trim('/'))
            .ToHashSet(StringComparer.Ordinal) ?? [];
        foreach (var f in files)
        {
            var path = f.Path;
            // TODO: also check for path traversal and access violation
            if (string.IsNullOrWhiteSpace(path))
            {
                Errors.Add(("Files Validation", $"File path cannot be empty"));
                continue;
            }
            var parts = path.Replace('\\', '/').Trim('/')
                .Split(['/', '\\']);
            if (parts.Length <= 1) continue;
            // exclude file name from path
            var parent = string.Join('/', parts[..^1]);
            if (!normalized.Contains(parent))
            {
                Errors.Add(("Files Validation", $"Parent directory '{parent}' is not defined in template"));
            }
        }
    }

    public ValidationResult TryValidate(Template? t)
    {
        Errors.Clear();
        if (t is null)
            return ValidationResult.Fail([("Initialization", "Template is null pointer")]);
        ValidateDirectories(t.Directories);
        ValidateFiles(t.Files, t.Directories);
        return Errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Fail(Errors);
    }
}
