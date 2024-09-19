public class Account
{
    public required string name { get; set; }
    public required string pin { get; set; }
    public decimal balance { get; set; }
    public List<Transaction> Transactions = new();

    public void RemoveAccount(List<Account> accounts)
    {
        accounts.Remove(this);
    }

    public void Deposit(decimal amount) { }
}
