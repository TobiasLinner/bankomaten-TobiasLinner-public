public class Account
{
    public int _CustomerID { get; private set; }
    public decimal _balance { get; private set; }

    public List<Transaction> Transactions = new();

    public Account(int customerID, decimal balance)
    {
        _CustomerID = customerID;
        _balance = balance;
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
        else
        {
            throw new ArgumentException("Felaktig summa");
        }
    }

    public void MoneyWithdraw(decimal amount)
    {
        if (amount <= _balance)
        {
            _balance -= amount;
            Transactions.Add(new Transaction(-amount));
        }
        else
        {
            throw new ArgumentException("För litet saldo");
        }
    }
}
