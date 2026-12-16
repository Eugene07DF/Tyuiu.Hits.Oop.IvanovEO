namespace MusicLibraryBlazor.Models;

public class Track
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public Guid ArtistId { get; set; }
    public string ArtistName { get; set; } = string.Empty;
    public string Album { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int ReleaseYear { get; set; } = DateTime.Now.Year;
    public int DurationSeconds { get; set; } = 180;
    public string? AudioUrl { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public string FormattedDuration
    {
        get
        {
            var ts = TimeSpan.FromSeconds(Math.Max(0, DurationSeconds));
            return ts.Hours > 0 ? ts.ToString(@"hh\:mm\:ss") : ts.ToString(@"mm\:ss");
        }
    }
}
