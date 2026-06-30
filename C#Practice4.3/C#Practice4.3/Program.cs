class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product("Ноутбук", 5),
            new Product("Мышь", 0),
            new Product("Клавиатура", 12),
            new Product("Монитор", 0),
            new Product("Наушники", 3),
        };

        Console.WriteLine("До удаления:");
        products.ForEach(p => Console.WriteLine($"  {p}"));

        int removed = products.RemoveAll(p => p.Stock == 0);

        Console.WriteLine($"\nУдалено товаров: {removed}");
        Console.WriteLine("После удаления:");
        products.ForEach(p => Console.WriteLine($"  {p}"));
    }
}
