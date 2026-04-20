using System.Text.Json;
using System.Text.Json.Serialization;

namespace AeroLab.Data.Sessions;

/// <summary>Stores session directories with a JSON manifest under the base path.</summary>
public sealed class SessionStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly string _basePath;

    public SessionStore(string basePath)
    {
        _basePath = basePath;
        Directory.CreateDirectory(_basePath);
    }

    public string BasePath => _basePath;

    public string GetSessionDirectory(Guid sessionId) => Path.Combine(_basePath, sessionId.ToString("D"));

    public SessionManifest CreateSession(string name)
    {
        var id = Guid.NewGuid();
        string dir = GetSessionDirectory(id);
        Directory.CreateDirectory(dir);
        Directory.CreateDirectory(Path.Combine(dir, "runs"));

        var manifest = new SessionManifest
        {
            Id = id,
            Name = name,
            CreatedAt = DateTimeOffset.UtcNow,
            RunIds = [],
        };

        SaveManifest(manifest);
        return manifest;
    }

    public void SaveManifest(SessionManifest manifest)
    {
        string dir = GetSessionDirectory(manifest.Id);
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "session.json");
        File.WriteAllText(path, JsonSerializer.Serialize(manifest, JsonOptions));
    }

    public SessionManifest? LoadManifest(Guid sessionId)
    {
        string path = Path.Combine(GetSessionDirectory(sessionId), "session.json");
        if (!File.Exists(path))
        {
            return null;
        }

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<SessionManifest>(json, JsonOptions);
    }

    public IReadOnlyList<Guid> ListSessions()
    {
        var ids = new List<Guid>();
        foreach (string dir in Directory.EnumerateDirectories(_basePath))
        {
            if (File.Exists(Path.Combine(dir, "session.json")) &&
                Guid.TryParse(Path.GetFileName(dir), out Guid id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }

    public string GetRunsDirectory(Guid sessionId) => Path.Combine(GetSessionDirectory(sessionId), "runs");
}
