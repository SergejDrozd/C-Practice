Console.Write("Введите исходную цену: ");
string? priceInput = Console.ReadLine();
if (!decimal.TryParse(priceInput, out decimal price))
{
    Console.WriteLine("Неверный формат ввода");
    return;
}

Console.Write("Введите процент скидки: ");
string? discountInput = Console.ReadLine();
if (!decimal.TryParse(discountInput, out decimal discountPercent))
{
    Console.WriteLine("Неверный формат ввода");
    return;
}

decimal discountAmount = price * discountPercent / 100;
decimal finalPrice = price - discountAmount;

Console.WriteLine($"Сумма скидки: {discountAmount:F2}");
Console.WriteLine($"Итоговая цена: {finalPrice:F2}");