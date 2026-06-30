class Program
{
    static void Main()
    {
        Console.Write("Сколько элементов добавить? ");
        int count = int.Parse(Console.ReadLine() ?? "0");

        IPlayable[] playlist = new IPlayable[count];

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nЭлемент {i + 1}:");
            Console.Write("Тип (1 — видео, 2 — аудио): ");
            string type = Console.ReadLine() ?? "";

            if (type == "1")
            {
                Console.Write("Название файла: ");
                string name = Console.ReadLine() ?? "";
                Console.Write("Длительность (с): ");
                int dur = int.Parse(Console.ReadLine() ?? "0");
                playlist[i] = new VideoFile(name, dur);
            }
            else
            {
                Console.Write("Название трека: ");
                string title = Console.ReadLine() ?? "";
                Console.Write("Исполнитель: ");
                string artist = Console.ReadLine() ?? "";
                Console.Write("Длительность (с): ");
                int dur = int.Parse(Console.ReadLine() ?? "0");
                playlist[i] = new AudioTrack(title, artist, dur);
            }
        }

        Console.WriteLine("\n=== Медиаплеер ===\n");

        foreach (IPlayable media in playlist)
        {
            media.Play();
            media.Pause();
            Console.WriteLine();
        }
    }
}
