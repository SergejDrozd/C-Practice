class AudioTrack : IPlayable
{
    public string Title { get; }
    public string Artist { get; }
    public int Duration { get; }

    public AudioTrack(string title, string artist, int duration)
    {
        Title = title;
        Artist = artist;
        Duration = duration;
    }

    public void Play()
    {
        Console.WriteLine($"Аудио \"{Title}\" — {Artist}, ({Duration}с) — воспроизведение запущено");
    }

    public void Pause()
    {
        Console.WriteLine($"Аудио \"{Title}\" — пауза, звук приостановлен");
    }
}