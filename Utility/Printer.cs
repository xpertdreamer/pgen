namespace Playground.Utility;

using Clr = ConsoleColor;

public static class Printer
{
    public static void PrintColor(string text, Clr color = Clr.White)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    public static void PrintTree(string path)
    {
        var root = new DirectoryInfo(path);
        if (!root.Exists)
        {
            PrintColor($"Root '{path}' not found", Clr.Red);
            return;
        }
        BuildEntries(root);
    }

    private static void BuildEntries(DirectoryInfo directory, int level = 0)
    {
        string indent = new string(' ', level*4);
        foreach (FileSystemInfo entry in directory.GetFileSystemInfos()
                 .OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase))
        {
            if ((entry.Attributes & FileAttributes.Directory) == FileAttributes.Directory)
            {
                PrintColor($"{indent}{entry.Name}\n", Clr.Blue);
                BuildEntries(new DirectoryInfo(entry.FullName), level + 1);
            }
            else
            {
                PrintColor($"{indent}{entry.Name}\n", Clr.Green);
            }
        }
    }
}
