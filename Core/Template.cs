using System.Text.Json.Serialization;

namespace Playground.Core;

public class TemplateFile {
    public string Path { get; set; } = "";
    public string Content { get; set; } = "";
}

public class Template {
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Directories { get; set; } = [];
    public List<TemplateFile> Files { get; set; } = [];

    public static Template Default { get; } = new();
}

// NOTE: reference - https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/source-generation
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive=true, WriteIndented=true)]
[JsonSerializable(typeof(Template))]
public partial class TemplateJsonContext : JsonSerializerContext;
