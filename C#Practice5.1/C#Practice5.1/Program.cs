class Program
{
    static void Main()
    {
        FileStream? fs = null;

        try
        {
            string path = "ewffwfwfwefwfqqqeqwdwfeqr.txt";
            Console.WriteLine($"Попытка открыть файл: {path}");

            fs = File.OpenRead(path);
            Console.WriteLine("Файл успешно открыт");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Ошибка: файл не найден — {ex.FileName}");
        }
        finally
        {
            if (fs != null)
            {
                fs.Close();
                Console.WriteLine("Файл найден?");
            }
            else
            {
                Console.WriteLine("Файл не открылся");
            }
        }
    }
}
