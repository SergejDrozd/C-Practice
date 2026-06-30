class Logger
{
    public static void Log(Exception ex)
    {
        Console.WriteLine($"Исключение: {ex.GetType().Name}: {ex.Message}");

        Exception? inner = ex.InnerException;
        while (inner != null)
        {
            Console.WriteLine($"  InnerException: {inner.GetType().Name}: {inner.Message}");
            inner = inner.InnerException;
        }
    }
}