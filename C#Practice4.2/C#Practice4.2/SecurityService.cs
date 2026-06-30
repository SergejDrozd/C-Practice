class SecurityService
{
    public void OnLargeWithdrawal(object? sender, WithdrawalEventArgs e)
    {
        Console.WriteLine($"  SecurityService: обнаружено крупное снятие {e.Amount} (лимит: {e.Limit})");
        e.IsBlocked = true;
        Console.WriteLine($"  SecurityService: операция заблокирована");
    }
}