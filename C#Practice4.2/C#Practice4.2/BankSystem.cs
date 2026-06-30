class BankSystem
{
    public decimal Balance { get; private set; }
    public decimal Limit { get; }

    public event EventHandler<WithdrawalEventArgs>? LargeWithdrawal;

    public BankSystem(decimal balance, decimal limit)
    {
        this.Balance = balance;
        this.Limit = limit;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount > this.Balance)
        {
            Console.WriteLine($"  Недостаточно средств (баланс: {this.Balance})");
            return false;
        }

        if (amount > Limit)
        {
            var args = new WithdrawalEventArgs(amount, Limit);
            LargeWithdrawal?.Invoke(this, args);

            if (args.IsBlocked)
            {
                Console.WriteLine($"  Снятие {amount} заблокировано службой безопасности");
                return false;
            }
        }

        this.Balance -= amount;
        Console.WriteLine($"  Снято {amount}, остаток: {this.Balance}");
        return true;
    }
}