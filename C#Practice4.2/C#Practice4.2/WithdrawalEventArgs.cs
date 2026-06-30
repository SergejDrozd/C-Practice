class WithdrawalEventArgs : EventArgs
{
    public decimal Amount { get; }
    public decimal Limit { get; }
    public bool IsBlocked { get; set; }

    public WithdrawalEventArgs(decimal amount, decimal limit)
    {
        Amount = amount;
        Limit = limit;
    }
}