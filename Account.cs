public class Account
{
    public required string name { get; set; }
    public required string pin { get; set; }
    private decimal balance;
    public decimal exampleStartMoney => balance;
    public List<Transaction> Transactions = new();

    public void RemoveAccount(List<Account> accounts)
    {
        accounts.Remove(this);
    }

    public void MoneyDeposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Transactions.Add(new Transaction(amount));
        }
    }

    public void MoneyWithdraw(decimal amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Transactions.Add(new Transaction(-amount));
        }
    }

    public decimal MoneyBalance()
    {
        return balance;
    }
}

public class Transaction
{
    public decimal Amount { get; set; }
    public DateTime TransactionTime { get; set; }

    public Transaction(decimal amount)
    {
        Amount = amount;
        TransactionTime = DateTime.Now;
    }
}
