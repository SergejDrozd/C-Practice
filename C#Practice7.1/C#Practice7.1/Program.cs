class Program
{
    static void Main()
    {
        Console.WriteLine($"Главный поток: {Thread.CurrentThread.ManagedThreadId}");

        Thread downloadThread = new Thread(new ParameterizedThreadStart(FileDownloader.Download));
        downloadThread.Start("document.pdf");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Главный поток: работа {i + 1}/5");
            Thread.Sleep(800);
        }

        downloadThread.Join();
        Console.WriteLine("Главный поток: скачивание завершено");
    }
}