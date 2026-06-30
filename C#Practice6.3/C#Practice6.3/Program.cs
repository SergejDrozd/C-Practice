class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product("Ноутбук", "Электроника", 120000m),
            new Product("Наушники", "Электроника", 15000m),
            new Product("Футболка", "Одежда", 3000m),
            new Product("Смартфон", "Электроника", 80000m),
            new Product("Джинсы", "Одежда", 7000m),
            new Product("Куртка", "Одежда", 15000m),
            new Product("Холодильник", "Бытовая техника", 60000m),
        };

        var groups = Product.GroupByCategory(products);

        Console.WriteLine("Максимальная цена в каждой категории:");
        foreach (var group in groups)
            Console.WriteLine($"  {group.Key}: {group.Max(p => p.Price)} руб.");
    }
}
