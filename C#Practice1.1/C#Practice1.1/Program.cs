string customerName;
while (true)
{
    Console.Write("Введите имя клиента: ");
    customerName = Console.ReadLine() ?? string.Empty;

    if (customerName.Any(char.IsDigit))
    {
        Console.WriteLine("Ошибка: имя не должно содержать цифр. Попробуйте снова.");
    }
    else
    {
        break;
    }
}

Console.Write("Введите название блюда: ");
string dishName = Console.ReadLine() ?? string.Empty;

int tableNumber;
while (true)
{
    Console.Write("Введите номер столика: ");
    string input = Console.ReadLine() ?? string.Empty;

    if (int.TryParse(input, out tableNumber))
    {
        break;
    }

    Console.WriteLine("Ошибка: номер столика должен быть целым числом. Попробуйте снова.");
}

Console.WriteLine();
Console.WriteLine($"ЧЕК ЗАКАЗА #001");
Console.WriteLine($"Здравствуйте, {customerName}!");
Console.WriteLine($"Ваш заказ: {dishName}");
Console.WriteLine($"Столик №{tableNumber}");
Console.WriteLine("Спасибо за ваш заказ! Приятного аппетита!");