class Program
{
    static void Main()
    {
        BankAccount acc1 = new BankAccount();
        Console.WriteLine($"acc1: {acc1.AccountNumber}, {acc1.Owner}, {acc1.Balance:C}");

        BankAccount acc2 = new BankAccount("Alice");
        Console.WriteLine($"acc2: {acc2.AccountNumber}, {acc2.Owner}, {acc2.Balance:C}");

        Console.Write("Введите начальный баланс: ");
        decimal balance = decimal.Parse(Console.ReadLine() ?? "0");

        BankAccount acc3 = BankAccount.Create(balance, "User");
        Console.WriteLine($"acc3: {acc3.AccountNumber}, {acc3.Owner}, {acc3.Balance:C}");
    }
}
