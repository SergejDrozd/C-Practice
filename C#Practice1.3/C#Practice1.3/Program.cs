class Program
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        double x1 = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введите второе число: ");
        double x2 = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введите третье число: ");
        double x3 = double.Parse(Console.ReadLine() ?? "0");

        MaxInThree maximum = new MaxInThree();
        double n = maximum.SearchMax(x1, x2, x3);

        Console.Write("Максимальное число: ");
        Console.WriteLine(n);
    }
}