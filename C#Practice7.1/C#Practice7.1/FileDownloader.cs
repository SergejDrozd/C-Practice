class FileDownloader
{
    public static void Download(object? fileNameObj)
    {
        string fileName = (string)fileNameObj!;
        Console.WriteLine($"  Поток {Thread.CurrentThread.ManagedThreadId}: Начало скачивания \"{fileName}\"");

        for (int i = 1; i <= 5; i++)
        {
            Thread.Sleep(1000);
            Console.WriteLine($"  Поток {Thread.CurrentThread.ManagedThreadId}: {fileName} — {i * 20}%");
        }

        Console.WriteLine($"  Поток {Thread.CurrentThread.ManagedThreadId}: \"{fileName}\" скачан");
    }
}