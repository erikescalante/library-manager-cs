using System.Text.Json;

namespace LibraryManagerCs.Persistence;

public class JsonFileManager
{
    /**** PROPERTIES ****/
    private static readonly JsonSerializerOptions _optionsWrite =
        new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    
    private static readonly JsonSerializerOptions _optionsRead =
        new() { PropertyNameCaseInsensitive = true };
    
    /**** METHODS ****/
    public static void WriteFile<T>(string path, List<T> data)
    {
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(data, _optionsWrite);
        File.WriteAllText(path, json);
    }
    
    public static List<T> ReadFile<T>(string path)
    {
        if (!File.Exists(path))
            return [];

        string json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        return JsonSerializer.Deserialize<List<T>>(json, _optionsRead)
               ?? throw new InvalidDataException($"El archivo '{path}' no contiene datos válidos.");
    }
}

