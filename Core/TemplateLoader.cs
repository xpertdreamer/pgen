using System.Text.Json;

namespace Playground.Core;

public class TemplateLoader {
    public static Template? Load(string path) {
        // try to get file. if doesn't exists - exit
        if (!System.IO.File.Exists(path)) {
            return null;
        }
        // if exists - try to deserialize
        using FileStream stream = File.OpenRead(path);
        return JsonSerializer.Deserialize(stream, TemplateJsonContext.Default.Template);
    }
}
