class BankAccount
{
    private static int nextAccountNumber = 1000;
    private decimal _balance;

    public string AccountNumber { get; }
    public string Owner { get; }

    public decimal Balance
    {
        get { return _balance; }
        private set
        {
            if (value < 0)
                throw new ArgumentException("Баланс не может быть отрицательным");
            _balance = value;
        }
    }

    private BankAccount(decimal balance, string owner)
    {
        Balance = balance;
        Owner = owner;
        AccountNumber = "ACC" + nextAccountNumber++;
    }

    public BankAccount()
    {
        Balance = 0;
        Owner = "Unknown";
        AccountNumber = "ACC" + nextAccountNumber++;
    }

    public BankAccount(string owner)
    {
        Balance = 0;
        Owner = owner;
        AccountNumber = "ACC" + nextAccountNumber++;
    }

    public static BankAccount Create(decimal initialBalance, string owner)
    {
        if (initialBalance < 0)
            throw new ArgumentException("Начальный баланс не может быть отрицательным");
        return new BankAccount(initialBalance, owner);
    }
}