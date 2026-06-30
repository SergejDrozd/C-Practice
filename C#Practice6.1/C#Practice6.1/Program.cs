class Program
{
    static void Main()
    {
        VisitorTracker tracker = new VisitorTracker();

        int[] inputIds = { 101, 102, 103, 101, 104, 102, 105 };

        Console.WriteLine("Добавление посетителей (с дубликатами):");
        foreach (int id in inputIds)
            tracker.Add(id);

        Console.WriteLine($"\nВсего уникальных: {tracker.Count}");
        tracker.PrintAll();

        Console.Write("\nПоиск 103: ");
        Console.WriteLine(tracker.Contains(103) ? "найден" : "не найден");

        Console.WriteLine("\nУдаление 102...");
        tracker.Remove(102);
        tracker.PrintAll();
    }
}
