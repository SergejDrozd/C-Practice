class Program
{
    static void Main()
    {
        BankSystem bank = new BankSystem(10000m, 5000m);
        SecurityService security = new SecurityService();

        bank.LargeWithdrawal += security.OnLargeWithdrawal;

        Console.WriteLine("=== Банковская система ===\n");

        Console.WriteLine("1. Снятие 3000 (в пределах лимита):");
        bank.Withdraw(3000m);

        Console.WriteLine("\n2. Снятие 6000 (превышает лимит):");
        bank.Withdraw(6000m);

        Console.WriteLine("\n3. Снятие 2000 (остаток после первого):");
        bank.Withdraw(2000m);
    }
}
