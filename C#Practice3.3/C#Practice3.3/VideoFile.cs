class VideoFile : IPlayable
{
    public string FileName { get; }
    public int Duration { get; }

    public VideoFile(string fileName, int duration)
    {
        FileName = fileName;
        Duration = duration;
    }

    public void Play()
    {
        Console.WriteLine($"Видео \"{FileName}\" ({Duration}с) — воспроизведение запущено");
    }

    public void Pause()
    {
        Console.WriteLine($"Видео \"{FileName}\" — пауза, кадр заморожен");
    }
}