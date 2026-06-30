class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }

    public Product(string name, string category, decimal price)
    {
        Name = name;
        Category = category;
        Price = price;
    }

    public static List<IGrouping<string, Product>> GroupByCategory(List<Product> products)
    {
        return products
            .GroupBy(p => p.Category)
            .ToList();
    }
}