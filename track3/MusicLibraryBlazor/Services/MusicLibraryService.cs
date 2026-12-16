using System.Text.Json;
using MusicLibraryBlazor.Models;

namespace MusicLibraryBlazor.Services;

public class MusicLibraryService
{
    private readonly string _dataFilePath;
    private readonly object _lock = new();
    private LibraryData _data;

    public event Action? OnChange;

    public MusicLibraryService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _dataFilePath = Path.Combine(dataDir, "library.json");
        _data = LoadOrSeed();
    }

    public IReadOnlyList<Artist> Artists
    {
        get { lock (_lock) return _data.Artists.OrderBy(a => a.Name).ToList(); }
    }

    public IReadOnlyList<Track> Tracks
    {
        get { lock (_lock) return _data.Tracks.ToList(); }
    }

    public IReadOnlyList<Playlist> Playlists
    {
        get { lock (_lock) return _data.Playlists.OrderBy(p => p.Name).ToList(); }
    }

    public IEnumerable<Track> QueryTracks(
        string? searchQuery = null,
        string? genre = null,
        Guid? artistId = null,
        SortField sortField = SortField.AddedAt,
        bool descending = true)
    {
        List<Track> snapshot;
        lock (_lock)
        {
            snapshot = _data.Tracks.ToList();
        }

        IEnumerable<Track> query = snapshot;

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var q = searchQuery.Trim();
            query = query.Where(t =>
                t.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                t.ArtistName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                t.Album.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                t.Genre.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(genre) && genre != "Все")
        {
            query = query.Where(t => string.Equals(t.Genre, genre, StringComparison.OrdinalIgnoreCase));
        }

        if (artistId.HasValue && artistId.Value != Guid.Empty)
        {
            query = query.Where(t => t.ArtistId == artistId.Value);
        }

        query = (sortField, descending) switch
        {
            (SortField.Title, false) => query.OrderBy(t => t.Title),
            (SortField.Title, true) => query.OrderByDescending(t => t.Title),

            (SortField.Artist, false) => query.OrderBy(t => t.ArtistName).ThenBy(t => t.Title),
            (SortField.Artist, true) => query.OrderByDescending(t => t.ArtistName).ThenBy(t => t.Title),

            (SortField.Album, false) => query.OrderBy(t => t.Album).ThenBy(t => t.Title),
            (SortField.Album, true) => query.OrderByDescending(t => t.Album).ThenBy(t => t.Title),

            (SortField.Genre, false) => query.OrderBy(t => t.Genre).ThenBy(t => t.Title),
            (SortField.Genre, true) => query.OrderByDescending(t => t.Genre).ThenBy(t => t.Title),

            (SortField.ReleaseYear, false) => query.OrderBy(t => t.ReleaseYear).ThenBy(t => t.Title),
            (SortField.ReleaseYear, true) => query.OrderByDescending(t => t.ReleaseYear).ThenBy(t => t.Title),

            (SortField.Duration, false) => query.OrderBy(t => t.DurationSeconds),
            (SortField.Duration, true) => query.OrderByDescending(t => t.DurationSeconds),

            (SortField.AddedAt, false) => query.OrderBy(t => t.AddedAt),
            (SortField.AddedAt, true) or _ => query.OrderByDescending(t => t.AddedAt)
        };

        return query.ToList();
    }

    public IReadOnlyList<string> GetGenres()
    {
        lock (_lock)
        {
            return _data.Tracks
                .Select(t => t.Genre)
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g)
                .ToList();
        }
    }

    public Track? GetTrackById(Guid id)
    {
        lock (_lock) return _data.Tracks.FirstOrDefault(t => t.Id == id);
    }

    public Artist AddOrGetArtist(string name, string country = "", string genre = "", string bio = "")
    {
        var cleanName = name.Trim();
        lock (_lock)
        {
            var existing = _data.Artists.FirstOrDefault(a =>
                string.Equals(a.Name, cleanName, StringComparison.OrdinalIgnoreCase));

            if (existing is not null)
            {
                if (!string.IsNullOrWhiteSpace(country) && string.IsNullOrWhiteSpace(existing.Country))
                    existing.Country = country.Trim();
                if (!string.IsNullOrWhiteSpace(genre) && string.IsNullOrWhiteSpace(existing.Genre))
                    existing.Genre = genre.Trim();
                if (!string.IsNullOrWhiteSpace(bio) && string.IsNullOrWhiteSpace(existing.Bio))
                    existing.Bio = bio.Trim();
                Save();
                NotifyStateChanged();
                return existing;
            }

            var artist = new Artist
            {
                Name = cleanName,
                Country = country.Trim(),
                Genre = genre.Trim(),
                Bio = bio.Trim()
            };
            _data.Artists.Add(artist);
            Save();
            NotifyStateChanged();
            return artist;
        }
    }

    public Track AddTrack(
        string title,
        string artistName,
        string album,
        string genre,
        int releaseYear,
        int durationSeconds,
        string? audioUrl = null,
        string? artistCountry = null,
        string? artistBio = null)
    {
        lock (_lock)
        {
            var artist = AddOrGetArtistInternal(
                artistName,
                artistCountry ?? "",
                genre,
                artistBio ?? "");

            var track = new Track
            {
                Title = title.Trim(),
                ArtistId = artist.Id,
                ArtistName = artist.Name,
                Album = string.IsNullOrWhiteSpace(album) ? "Сингл" : album.Trim(),
                Genre = string.IsNullOrWhiteSpace(genre) ? "Разное" : genre.Trim(),
                ReleaseYear = releaseYear > 1900 ? releaseYear : DateTime.Now.Year,
                DurationSeconds = Math.Max(10, durationSeconds),
                AudioUrl = string.IsNullOrWhiteSpace(audioUrl) ? null : audioUrl.Trim(),
                AddedAt = DateTime.UtcNow
            };

            _data.Tracks.Add(track);
            Save();
            NotifyStateChanged();
            return track;
        }
    }

    public void DeleteTrack(Guid trackId)
    {
        lock (_lock)
        {
            var track = _data.Tracks.FirstOrDefault(t => t.Id == trackId);
            if (track is null) return;

            _data.Tracks.Remove(track);
            foreach (var playlist in _data.Playlists)
            {
                playlist.TrackIds.RemoveAll(id => id == trackId);
            }

            Save();
            NotifyStateChanged();
        }
    }

    public Playlist CreatePlaylist(string name, string description = "")
    {
        lock (_lock)
        {
            var playlist = new Playlist
            {
                Name = name.Trim(),
                Description = description.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _data.Playlists.Add(playlist);
            Save();
            NotifyStateChanged();
            return playlist;
        }
    }

    public void DeletePlaylist(Guid playlistId)
    {
        lock (_lock)
        {
            _data.Playlists.RemoveAll(p => p.Id == playlistId);
            Save();
            NotifyStateChanged();
        }
    }

    public void AddTrackToPlaylist(Guid playlistId, Guid trackId)
    {
        lock (_lock)
        {
            var playlist = _data.Playlists.FirstOrDefault(p => p.Id == playlistId);
            var trackExists = _data.Tracks.Any(t => t.Id == trackId);
            if (playlist is null || !trackExists) return;

            if (!playlist.TrackIds.Contains(trackId))
            {
                playlist.TrackIds.Add(trackId);
                Save();
                NotifyStateChanged();
            }
        }
    }

    public void RemoveTrackFromPlaylist(Guid playlistId, Guid trackId)
    {
        lock (_lock)
        {
            var playlist = _data.Playlists.FirstOrDefault(p => p.Id == playlistId);
            if (playlist is null) return;

            if (playlist.TrackIds.Remove(trackId))
            {
                Save();
                NotifyStateChanged();
            }
        }
    }

    public void MoveTrackInPlaylist(Guid playlistId, Guid trackId, int direction)
    {
        lock (_lock)
        {
            var playlist = _data.Playlists.FirstOrDefault(p => p.Id == playlistId);
            if (playlist is null) return;

            var index = playlist.TrackIds.IndexOf(trackId);
            if (index < 0) return;

            var newIndex = index + direction;
            if (newIndex < 0 || newIndex >= playlist.TrackIds.Count) return;

            playlist.TrackIds.RemoveAt(index);
            playlist.TrackIds.Insert(newIndex, trackId);
            Save();
            NotifyStateChanged();
        }
    }

    public List<Track> GetPlaylistTracks(Guid playlistId)
    {
        lock (_lock)
        {
            var playlist = _data.Playlists.FirstOrDefault(p => p.Id == playlistId);
            if (playlist is null) return new List<Track>();

            var map = _data.Tracks.ToDictionary(t => t.Id);
            var result = new List<Track>();
            foreach (var id in playlist.TrackIds)
            {
                if (map.TryGetValue(id, out var track))
                {
                    result.Add(track);
                }
            }
            return result;
        }
    }

    public void ResetToDefaultSampleData()
    {
        lock (_lock)
        {
            _data = CreateSeedData();
            Save();
            NotifyStateChanged();
        }
    }

    private Artist AddOrGetArtistInternal(string name, string country, string genre, string bio)
    {
        var cleanName = name.Trim();
        var existing = _data.Artists.FirstOrDefault(a =>
            string.Equals(a.Name, cleanName, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            return existing;
        }

        var artist = new Artist
        {
            Name = cleanName,
            Country = country.Trim(),
            Genre = genre.Trim(),
            Bio = bio.Trim()
        };
        _data.Artists.Add(artist);
        return artist;
    }

    private LibraryData LoadOrSeed()
    {
        if (File.Exists(_dataFilePath))
        {
            try
            {
                var json = File.ReadAllText(_dataFilePath);
                var loaded = JsonSerializer.Deserialize<LibraryData>(json);
                if (loaded is not null && loaded.Tracks.Count > 0)
                {
                    return loaded;
                }
            }
            catch
            {
                // Fallback to seed data if corrupted
            }
        }

        var seed = CreateSeedData();
        _data = seed;
        Save();
        return seed;
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_data, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_dataFilePath, json);
    }

    private void NotifyStateChanged() => OnChange?.Invoke();

    private static LibraryData CreateSeedData()
    {
        var a1 = new Artist
        {
            Name = "Synthwave Collective",
            Country = "Германия",
            Genre = "Synthwave",
            Bio = "Проект в духе ретро-электроники и ночных поездок по автобану."
        };
        var a2 = new Artist
        {
            Name = "Nordic Echoes",
            Country = "Швеция",
            Genre = "Ambient",
            Bio = "Атмосферные синтезаторные полотна и минималистичные текстуры."
        };
        var a3 = new Artist
        {
            Name = "Urban Pulse",
            Country = "Россия",
            Genre = "Electronic",
            Bio = "Динамичный электронный грув, бас-линии и современные ритмы."
        };
        var a4 = new Artist
        {
            Name = "Velvet Strings",
            Country = "Великобритания",
            Genre = "Lo-Fi",
            Bio = "Тёплые аккорды электропиано и расслабленный бит для работы и отдыха."
        };

        var t1 = new Track
        {
            Title = "Midnight Autobahn",
            ArtistId = a1.Id,
            ArtistName = a1.Name,
            Album = "Neon Horizon",
            Genre = "Synthwave",
            ReleaseYear = 2024,
            DurationSeconds = 214,
            AddedAt = DateTime.UtcNow.AddDays(-6)
        };
        var t2 = new Track
        {
            Title = "Silver Fjord",
            ArtistId = a2.Id,
            ArtistName = a2.Name,
            Album = "Winter Silence",
            Genre = "Ambient",
            ReleaseYear = 2023,
            DurationSeconds = 268,
            AddedAt = DateTime.UtcNow.AddDays(-5)
        };
        var t3 = new Track
        {
            Title = "Concrete Beat",
            ArtistId = a3.Id,
            ArtistName = a3.Name,
            Album = "Night Shift",
            Genre = "Electronic",
            ReleaseYear = 2025,
            DurationSeconds = 186,
            AddedAt = DateTime.UtcNow.AddDays(-4)
        };
        var t4 = new Track
        {
            Title = "Rainy Window Tape",
            ArtistId = a4.Id,
            ArtistName = a4.Name,
            Album = "Late Study",
            Genre = "Lo-Fi",
            ReleaseYear = 2024,
            DurationSeconds = 152,
            AddedAt = DateTime.UtcNow.AddDays(-3)
        };
        var t5 = new Track
        {
            Title = "Chrome Horizon",
            ArtistId = a1.Id,
            ArtistName = a1.Name,
            Album = "Neon Horizon",
            Genre = "Synthwave",
            ReleaseYear = 2024,
            DurationSeconds = 231,
            AddedAt = DateTime.UtcNow.AddDays(-2)
        };
        var t6 = new Track
        {
            Title = "Voltage Drive",
            ArtistId = a3.Id,
            ArtistName = a3.Name,
            Album = "Night Shift",
            Genre = "Electronic",
            ReleaseYear = 2026,
            DurationSeconds = 198,
            AddedAt = DateTime.UtcNow.AddDays(-1)
        };

        var p1 = new Playlist
        {
            Name = "Ночной драйв",
            Description = "Энергичные электронные и синтвейв-треки для дороги и тренировки.",
            TrackIds = new List<Guid> { t1.Id, t3.Id, t5.Id, t6.Id }
        };
        var p2 = new Playlist
        {
            Name = "Фокус и код",
            Description = "Спокойный эмбиент и lo-fi для написания кода и концентрации.",
            TrackIds = new List<Guid> { t2.Id, t4.Id }
        };

        return new LibraryData
        {
            Artists = new List<Artist> { a1, a2, a3, a4 },
            Tracks = new List<Track> { t1, t2, t3, t4, t5, t6 },
            Playlists = new List<Playlist> { p1, p2 }
        };
    }

    private sealed class LibraryData
    {
        public List<Artist> Artists { get; set; } = new();
        public List<Track> Tracks { get; set; } = new();
        public List<Playlist> Playlists { get; set; } = new();
    }
}
