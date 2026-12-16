using MusicLibraryBlazor.Models;

namespace MusicLibraryBlazor.Services;

public class PlayerStateService
{
    private readonly List<Track> _queue = new();
    private int _currentIndex = -1;

    public event Action? OnPlaybackStateChanged;

    public Track? CurrentTrack =>
        _currentIndex >= 0 && _currentIndex < _queue.Count ? _queue[_currentIndex] : null;

    public IReadOnlyList<Track> Queue => _queue;
    public int CurrentIndex => _currentIndex;
    public bool IsPlaying { get; private set; }
    public int PositionSeconds { get; private set; }
    public double Volume { get; private set; } = 0.7;

    public void PlayTrack(Track track, IEnumerable<Track>? contextQueue = null)
    {
        if (contextQueue is not null)
        {
            var list = contextQueue.ToList();
            if (list.Count > 0)
            {
                _queue.Clear();
                _queue.AddRange(list);
                var idx = _queue.FindIndex(t => t.Id == track.Id);
                _currentIndex = idx >= 0 ? idx : 0;
            }
            else
            {
                SetSingleTrackQueue(track);
            }
        }
        else
        {
            var existingIdx = _queue.FindIndex(t => t.Id == track.Id);
            if (existingIdx >= 0)
            {
                _currentIndex = existingIdx;
            }
            else
            {
                _queue.Add(track);
                _currentIndex = _queue.Count - 1;
            }
        }

        PositionSeconds = 0;
        IsPlaying = true;
        NotifyChanged();
    }

    public void TogglePlayPause()
    {
        if (CurrentTrack is null) return;
        IsPlaying = !IsPlaying;
        NotifyChanged();
    }

    public void PlayNext()
    {
        if (_queue.Count == 0) return;
        _currentIndex = (_currentIndex + 1) % _queue.Count;
        PositionSeconds = 0;
        IsPlaying = true;
        NotifyChanged();
    }

    public void PlayPrevious()
    {
        if (_queue.Count == 0) return;
        if (PositionSeconds > 3)
        {
            PositionSeconds = 0;
            NotifyChanged();
            return;
        }
        _currentIndex = (_currentIndex - 1 + _queue.Count) % _queue.Count;
        PositionSeconds = 0;
        IsPlaying = true;
        NotifyChanged();
    }

    public void SeekTo(int seconds)
    {
        if (CurrentTrack is null) return;
        PositionSeconds = Math.Clamp(seconds, 0, Math.Max(0, CurrentTrack.DurationSeconds));
        NotifyChanged();
    }

    public void TickOneSecond()
    {
        if (!IsPlaying || CurrentTrack is null) return;

        PositionSeconds++;
        if (PositionSeconds >= CurrentTrack.DurationSeconds)
        {
            if (_queue.Count > 1)
            {
                PlayNext();
            }
            else
            {
                PositionSeconds = 0;
                IsPlaying = false;
                NotifyChanged();
            }
            return;
        }

        NotifyChanged();
    }

    public void SetVolume(double volume)
    {
        Volume = Math.Clamp(volume, 0.0, 1.0);
        NotifyChanged();
    }

    public void RemoveTrackFromQueue(Guid trackId)
    {
        var wasCurrent = CurrentTrack?.Id == trackId;
        var idx = _queue.FindIndex(t => t.Id == trackId);
        if (idx < 0) return;

        _queue.RemoveAt(idx);
        if (_queue.Count == 0)
        {
            _currentIndex = -1;
            IsPlaying = false;
            PositionSeconds = 0;
        }
        else if (wasCurrent)
        {
            _currentIndex = Math.Clamp(idx, 0, _queue.Count - 1);
            PositionSeconds = 0;
        }
        else if (idx < _currentIndex)
        {
            _currentIndex--;
        }

        NotifyChanged();
    }

    private void SetSingleTrackQueue(Track track)
    {
        _queue.Clear();
        _queue.Add(track);
        _currentIndex = 0;
    }

    private void NotifyChanged() => OnPlaybackStateChanged?.Invoke();
}
