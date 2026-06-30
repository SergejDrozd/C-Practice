class Program
{
    static void Main()
    {
        int size = 1_000_000;
        int[] numbers = new int[size];
        Random rnd = new Random();

        Console.WriteLine("Генерация массива...");
        for (int i = 0; i < size; i++)
            numbers[i] = rnd.Next(0, 100_000);

        Console.WriteLine("Запуск поиска дубликатов в фоновой задаче...");
        Task<List<int>> task = Task.Run(() => DuplicateFinder.FindDuplicates(numbers));

        Console.WriteLine("Главный поток выполняет другие действия...");
        for (int i = 0; i < 3; i++)
        {
            Thread.Sleep(500);
            Console.WriteLine($"Главный поток: работа {i + 1}/3");
        }

        task.Wait();

        Console.WriteLine($"\nНайдено дубликатов: {task.Result.Count}");
        if (task.Result.Count > 0)
        {
            Console.Write("Первые 10: ");
            Console.WriteLine(string.Join(", ", task.Result.Take(10)));
        }
    }
}