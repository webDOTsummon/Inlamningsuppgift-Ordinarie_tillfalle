using Infrastructure.Interfaces;
using System.Text.Json;

namespace Infrastructure.Services;

public class JsonFileService(string filePath, JsonSerializerOptions? options = null) : IFileService
{
    private readonly string _filePath = filePath;
    private readonly JsonSerializerOptions _options = options ?? new (JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };


    public bool SaveToFile(string content)
    {
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) )
                Directory.CreateDirectory(directory);

                File.WriteAllText(_filePath, content);
                return true;
        }

        catch
        {
            return false;
        }
    }

    public string LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return string.Empty;

        return File.ReadAllText(_filePath);
    }


    public bool SaveToFile<T>(T content)
    {
        try
        {
            var json = JsonSerializer.Serialize(content, _options);
            return SaveToFile(json);
        }
        catch
        {
            return false;
        }
    }

    public T? LoadFromFile<T>()
    {
        try
        {
            var content = LoadFromFile();
            if (string.IsNullOrWhiteSpace(content))
                return default;
            return JsonSerializer.Deserialize<T>(content);
        }
        catch
        {
            return default;
        }
    }
}
