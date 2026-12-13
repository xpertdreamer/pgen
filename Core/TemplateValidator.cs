namespace Playground.Core;

class TemplateValidator
{
    private readonly List<(string, string)> errors = [];

    private bool IsPathWithin(string path, string basePath)
    {
        if (Path.IsPathRooted(path))
            return false;
        var full = Path.GetFullPath(basePath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        var fullTarget = Path.GetFullPath(Path.Combine(basePath, path));
        var parts = path.Replace('\\', '/').Trim('/').Split(['/']);
        return fullTarget.StartsWith(full, OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
    }

    private void ValidateDirectories(List<string>? dirs)
    {
        // handle template null pointer
        if (dirs is null) return;
        // check if we have directories in template
        if (dirs.Count == 0) return;
        foreach (var d in dirs)
        {
            if (string.IsNullOrWhiteSpace(d))
            {
                errors.Add(("Directories Validation", "Path cannot be empty"));
                continue;
            }
            if (!IsPathWithin(d, Directory.GetCurrentDirectory()))
            {
                errors.Add(("Directories Validation", "Path must be within current directory or next-levels directories"));
                continue;
            }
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
            if (string.IsNullOrWhiteSpace(path))
            {
                errors.Add(("Files Validation", $"File path cannot be empty"));
                continue;
            }
            if (!IsPathWithin(path, Directory.GetCurrentDirectory()))
            {
                errors.Add(("Files Validation", "File path must be within current directory or next-levels directories"));
                continue;
            }
            var parts = path.Replace('\\', '/').Trim('/')
                .Split(['/', '\\']);
            if (parts.Length <= 1) continue;
            // exclude file name from path
            var parent = string.Join('/', parts[..^1]);
            if (!normalized.Contains(parent))
            {
                errors.Add(("Files Validation", $"Parent directory '{parent}' is not defined in template"));
            }
        }
    }

    public ValidationResult TryValidate(Template? t)
    {
        errors.Clear();
        if (t is null)
            return ValidationResult.Fail([("Initialization", "Template is null pointer")]);
        ValidateDirectories(t.Directories);
        ValidateFiles(t.Files, t.Directories);
        return errors.Count == 0 ? ValidationResult.Success() : ValidationResult.Fail(errors);
    }
}
