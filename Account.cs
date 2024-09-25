public class Account
{
    public int _CustomerID { get; private set; }
    public decimal _Balance { get; private set; }
    public List<Transaction> Transactions = new();

    public Account(int customerID, decimal balance)
    {
        _CustomerID = customerID;
        _Balance = balance;
    }

    public void RemoveAccount(List<Account> accounts)
    {
        accounts.Remove(this);
    }

    public void MoneyDeposit(decimal amount)
    {
        if (amount > 0)
        {
            _Balance += amount;
            Transactions.Add(new Transaction(amount));
        }
    }

    public void MoneyWithdraw(decimal amount)
    {
        if (amount <= _Balance)
        {
            _Balance -= amount;
            Transactions.Add(new Transaction(-amount));
        }
    }
}

/* public class Transaction
{
    public decimal Amount { get; set; }
    public DateTime TransactionTime { get; set; }

    public Transaction(decimal amount)
    {
        Amount = amount;
        TransactionTime = DateTime.Now;
    }
} */
