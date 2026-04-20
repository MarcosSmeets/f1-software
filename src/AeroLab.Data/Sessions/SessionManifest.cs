namespace AeroLab.Data.Sessions;

public sealed class SessionManifest
{
    public Guid Id { get; set; }

    public string Name { get; set; } = "";

    public DateTimeOffset CreatedAt { get; set; }

    public List<Guid> RunIds { get; set; } = [];
}
