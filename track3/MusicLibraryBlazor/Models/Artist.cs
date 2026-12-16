namespace MusicLibraryBlazor.Models;

public class Artist
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
}
