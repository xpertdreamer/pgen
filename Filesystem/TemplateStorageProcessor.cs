using System.Security.Cryptography;
using System.Text;

using static Playground.Utility.Printer;

namespace Playground.Filesystem;

using Pair = (string, string);

class TemplateStorageProcessor
{
    private const string StorageFileName = "playground_storage.bin";
    private const int MaxPath = 512;
    private const int RecordSize = SHA256.HashSizeInBytes + MaxPath;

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
    public void AppendTemplate(string name, string templatePath)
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

        Span<byte> targetName = stackalloc byte[SHA256.HashSizeInBytes];
        if (Encoding.UTF8.GetByteCount(name) > SHA256.HashSizeInBytes) return;
        Encoding.UTF8.GetBytes(name, targetName);
        if (FindExistingRecord(fs, targetName, name))
        {
            Errors.Add(("Appending To Storage", "Given Name Too Long (> 32 bytes)"));
            ErrorIndicator = true;
            return;
        }

        Span<byte> record = stackalloc byte[RecordSize];
        targetName.CopyTo(record[..SHA256.HashSizeInBytes]);
        Encoding.UTF8.GetBytes(templatePath, record[SHA256.HashSizeInBytes..]);

        WriteNew(fs, record);
        RecalculateIcv(fs);
    }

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
        uint i = 0;
        while (fs.Position + RecordSize <= fs.Length)
        {
            fs.ReadExactly(currentNameBytes);
            string currentName = Encoding.UTF8.GetString(currentNameBytes).TrimEnd('\0');

            PrintColor($"{i}. {currentName}\n");

            fs.Seek(MaxPath, SeekOrigin.Current);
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
            fs.Position = fs.Length;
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
            fs.Seek(MaxPath, SeekOrigin.Current);
        }
        return false;
    }
}
