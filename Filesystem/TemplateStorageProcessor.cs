// TODO: recovering on error

using System.Security.Cryptography;
using System.Text;

using static Playground.Utility.Printer;

namespace Playground.Filesystem;

using Pair = (string, string);

class TemplateStorageProcessor
{
    private const string StorageFileName = "playground_storage.bin";
    private const int MaxPath = 512;
    private const int MaxDescription = 2048;
    private const int RecordSize = SHA256.HashSizeInBytes + MaxPath + MaxDescription;

    private readonly string storagePath;

    public bool ErrorIndicator { get; set; } = false;

    public List<Pair> Errors { get; } = [];

    public TemplateStorageProcessor(string localPath)
    {
        storagePath = Path.Combine(localPath, StorageFileName);
    }

    public bool CheckStorageExists()
    {
        return File.Exists(storagePath);
    }

    public void InitStorage()
    {
        if (File.Exists(storagePath))
        {
            try
            {
                File.Delete(storagePath);
                string? storageDir = Path.GetDirectoryName(storagePath);
                if (storageDir is null)
                {
                    throw new Exception("Cannot get storage path");
                }
                foreach (var entry in Directory.GetFiles(storageDir))
                {
                    if (entry.EndsWith(".json"))
                    {
                        File.Delete(entry);
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.Add(("Storage Initialization", $"Cannot delete old storage files: {ex.Message}"));
                ErrorIndicator = true;
                return;
            }
        }

        try
        {
            using var fs = new FileStream(storagePath, FileMode.CreateNew, FileAccess.Write);
            using var writer = new BinaryWriter(fs, Encoding.UTF8);

            Span<byte> initialIcv = stackalloc byte[SHA256.HashSizeInBytes];
            SHA256.HashData(ReadOnlySpan<byte>.Empty, initialIcv);
            writer.Write(initialIcv);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Errors.Add(("Storage Initialization", $"Cannot Create New Storage File: {ex.Message}"));
            ErrorIndicator = true;
            return;
        }
    }

    // TODO: replace SHA256 with something restorable (for now just using utf-8 encoding)
    public void AppendTemplate(string name, string templatePath, string description)
    {
        int pathByteCount = Encoding.UTF8.GetByteCount(templatePath);
        if (pathByteCount > MaxPath)
        {
            Errors.Add(("Appending To Storage", "File path too long"));
            ErrorIndicator = true;
            return;
        }
        if (!CheckStorageExists())
        {
            Errors.Add(("Appending To Storage", "Storage file does not exist"));
            ErrorIndicator = true;
            return;
        }

        using var fs = new FileStream(storagePath, FileMode.Open, FileAccess.ReadWrite);
        if (!CheckStorage(fs)) return;

        Span<byte> record = stackalloc byte[RecordSize];
        if (Encoding.UTF8.GetByteCount(name) > SHA256.HashSizeInBytes)
        {
            Errors.Add(("Appending To Storage", "Given Name Too Long (> 32 bytes)"));
            ErrorIndicator = true;
            return;
        }
        Encoding.UTF8.GetBytes(name, record[..SHA256.HashSizeInBytes]);
        if (FindExistingRecord(fs, record[..SHA256.HashSizeInBytes], name)) return;

        if (Encoding.UTF8.GetByteCount(description) > MaxDescription)
        {
            Errors.Add(("Appending To Storage", "Given Description Too Long (> 2048 bytes)"));
            ErrorIndicator = true;
            return;
        }
        Encoding.UTF8.GetBytes(templatePath, record[SHA256.HashSizeInBytes..(MaxPath + SHA256.HashSizeInBytes)]);
        Encoding.UTF8.GetBytes(description, record[(SHA256.HashSizeInBytes + MaxPath)..]);

        WriteNew(fs, record);
        RecalculateIcv(fs);
    }

    private bool CheckName(string name, string phase)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Errors.Add((phase, "Template name cannot be empty"));
            ErrorIndicator = true;
            return false;
        }

        if (Encoding.UTF8.GetByteCount(name) > SHA256.HashSizeInBytes)
        {
            Errors.Add((phase, "Template name exceeds maximum length"));
            ErrorIndicator = true;
            return false;
        }
        return true;
    }

    private bool RemoveFile(string name)
    {
        try
        {
            string? storageDir = Path.GetDirectoryName(storagePath);
            if (storageDir is null)
            {
                throw new ArgumentException("Cannot get storage path");
            }
            string nameWithExt = $"{name}.json";
            foreach (var entry in Directory.GetFiles(storageDir))
            {
                if (Path.GetFileName(entry) == nameWithExt)
                {
                    File.Delete(entry);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            ErrorIndicator = true;
            Errors.Add(("Removing Template File", $"Some Error Occurred: {ex.Message}"));
            return false;
        }

        return true;
    }

    public void RemoveTemplate(string name)
    {
        if (!CheckName(name, "Removing From Storage")) return;
        if (!CheckStorageExists())
        {
            Errors.Add(("Removing From Storage", "Storage file does not exist"));
            ErrorIndicator = true;
            return;
        }
        using var fs = new FileStream(storagePath, FileMode.Open, FileAccess.ReadWrite);
        if (!CheckStorage(fs)) return;

        Span<byte> givenNameBytes = stackalloc byte[SHA256.HashSizeInBytes];
        Encoding.UTF8.GetBytes(name, givenNameBytes);
        var pos = FindPosition(fs, givenNameBytes);
        if (pos == -1)
        {
            Errors.Add(("Removing From Storage", "Cannot find record with given name"));
            ErrorIndicator = true;
            return;
        }

        if (!RemoveFile(name)) return;
        RemoveByPosition(fs, pos);
        RecalculateIcv(fs);
    }

    public string? GetTemplatePath(string name)
    {
        if (!CheckName(name, "Getting Template From Storage")) return null;
        if (!CheckStorageExists())
        {
            Errors.Add(("Getting Template From Storage", "Storage file doesn't exist"));
            ErrorIndicator = true;
            return null;
        }

        using var fs = new FileStream(storagePath, FileMode.Open, FileAccess.Read);
        if (!CheckStorage(fs)) return null;

        Span<byte> givenNameBytes = stackalloc byte[SHA256.HashSizeInBytes];
        Encoding.UTF8.GetBytes(name, givenNameBytes);

        var pos = FindPosition(fs, givenNameBytes);
        if (pos == -1)
        {
            Errors.Add(("Getting Template From Storage", "Cannot find record with given name"));
            ErrorIndicator = true;
            return null;
        }

        return GetPathByName(fs, pos);
    }

    // TODO: use StringBuilder to reduce the number of allocations
    public bool ListRecords()
    {
        if (!CheckStorageExists())
        {
            Errors.Add(("Listing Records", "Storage file does not exist"));
            ErrorIndicator = true;
            return false;
        }

        using var fs = new FileStream(storagePath, FileMode.Open, FileAccess.Read);
        fs.Position = SHA256.HashSizeInBytes;

        Span<byte> currentNameBytes = stackalloc byte[SHA256.HashSizeInBytes];
        Span<byte> currentDescriptionBytes = stackalloc byte[MaxDescription];
        uint i = 1;
        while (fs.Position + RecordSize <= fs.Length)
        {
            fs.ReadExactly(currentNameBytes);
            if (!currentNameBytes.ContainsAnyExcept((byte)0)) continue;
            fs.Seek(MaxPath, SeekOrigin.Current);
            fs.ReadExactly(currentDescriptionBytes);
            string currentName = Encoding.UTF8.GetString(currentNameBytes).TrimEnd('\0');
            string currentDescription = Encoding.UTF8.GetString(currentDescriptionBytes).TrimEnd('\0');

            PrintColor($"{i}. {currentName, -SHA256.HashSizeInBytes} - "
                       + $"{(string.IsNullOrEmpty(currentDescription) ? "none" : currentDescription)}\n");
            ++i;
        }

        return true;
    }

    private void RecalculateIcv(FileStream fs)
    {
        fs.Position = SHA256.HashSizeInBytes;
        Span<byte> newHeader = stackalloc byte[SHA256.HashSizeInBytes];
        SHA256.HashData(fs, newHeader);

        fs.Position = 0;
        using (var writer = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(newHeader);
        }
    }

    private void WriteNew(FileStream fs, Span<byte> record)
    {
        using (var writer = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: true))
        {
            fs.Seek(SHA256.HashSizeInBytes, SeekOrigin.Begin);
            Span<byte> buffer = stackalloc byte[RecordSize];
            while (fs.Position + RecordSize <= fs.Length)
            {
                fs.ReadExactly(buffer);
                if (!buffer.ContainsAnyExcept((byte)0))
                {
                    fs.Position -= RecordSize;
                    writer.Write(record);
                    return;
                }
            }
            fs.Seek(0, SeekOrigin.End);
            writer.Write(record);
        }
    }

    private bool CheckStorage(FileStream fs)
    {
        if (fs.Length < SHA256.HashSizeInBytes || (fs.Length - SHA256.HashSizeInBytes) % RecordSize != 0)
        {
            ErrorIndicator = true;
            Errors.Add(("Storage Check", "Storage File Is Corrupted or Truncated"));
            return false;
        }

        Span<byte> header = stackalloc byte[SHA256.HashSizeInBytes];
        fs.Position = 0;
        fs.ReadExactly(header);

        Span<byte> expectedHeader = stackalloc byte[SHA256.HashSizeInBytes];
        SHA256.HashData(fs, expectedHeader);
        if (!header.SequenceEqual(expectedHeader))
        {
            ErrorIndicator = true;
            Errors.Add(("Storage Check", "Storage File Is Corrupted"));
            return false;
        }

        return true;
    }

    private bool FindExistingRecord(FileStream fs, Span<byte> targetName, string name)
    {
        fs.Position = SHA256.HashSizeInBytes;
        Span<byte> existingName = stackalloc byte[SHA256.HashSizeInBytes];

        while (fs.Position + RecordSize <= fs.Length)
        {
            fs.ReadExactly(existingName);
            if (existingName.SequenceEqual(targetName))
            {
                Errors.Add(("Appending To Storage", $"Template With Given Name Already Exists: {name}"));
                ErrorIndicator = true;
                return true;
            }
            fs.Seek(MaxPath + MaxDescription, SeekOrigin.Current);
        }
        return false;
    }

    private long FindPosition(FileStream fs, Span<byte> targetName)
    {
        fs.Position = SHA256.HashSizeInBytes;

        Span<byte> currentName = stackalloc byte[SHA256.HashSizeInBytes];

        while (fs.Position + RecordSize <= fs.Length)
        {
            fs.ReadExactly(currentName);
            if (currentName.SequenceEqual(targetName))
            {
                return fs.Position - SHA256.HashSizeInBytes;
            }
            fs.Seek(MaxPath + MaxDescription, SeekOrigin.Current);
        }

        return -1;
    }

    private void RemoveByPosition(FileStream fs, long position)
    {
        fs.Position = position;
        Span<byte> zeroed = stackalloc byte[RecordSize];
        fs.Write(zeroed);
    }

    private string GetPathByName(FileStream fs, long position)
    {
        fs.Seek(position + SHA256.HashSizeInBytes, SeekOrigin.Begin);

        Span<byte> pathBytes = stackalloc byte[MaxPath];
        fs.ReadExactly(pathBytes);

        string path = Encoding.UTF8.GetString(pathBytes).Trim('\0');

        return path;
    }
}
