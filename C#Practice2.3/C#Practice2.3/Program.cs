class Program
{
    static void Main()
    {
        Random rnd = new Random();
        int size = 10;
        int[] numbers = new int[size];

        for (int i = 0; i < size; i++)
            numbers[i] = rnd.Next(-100, 101);

        Console.WriteLine("Исходный массив:");
        Console.WriteLine(string.Join(" ", numbers));

        ArrayInverter inverter = new ArrayInverter();
        inverter.Invert(numbers);

        Console.WriteLine("Инвертированный массив:");
        Console.WriteLine(string.Join(" ", numbers));
    }
}
