public class Account
{
    private int _CustomerID { get; set; }
    private decimal _balance;
    public List<Transaction> Transactions = new();

    public Account(int accnumber, decimal balance)
    {
        _CustomerID = accnumber;
        _balance = balance;
    }

    public int GetCustomerID()
    {
        return _CustomerID;
    }

    public void RemoveAccount(List<Account> accounts)
    {
        accounts.Remove(this);
    }

    public void MoneyDeposit(decimal amount)
    {
        if (amount > 0)
        {
            _balance += amount;
            Transactions.Add(new Transaction(amount));
        }
    }

    public void MoneyWithdraw(decimal amount)
    {
        if (amount <= _balance)
        {
            _balance -= amount;
            Transactions.Add(new Transaction(-amount));
        }
    }

    public decimal GetBalance()
    {
        return _balance;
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
