public class Customer
{
    public string Name { get; set; }
    public string Password { get; set; }

    public List<Account> bankaccounts = new();

    public Customer(string name, string password)
    {
        Name = name;
        Password = password;
        List<Account> bankaccounts = [new Account(1001, 0), new Account(1002, 0)];
        /*      -- Samma sak som
                -- List<Account> bankaccounts = new();
                -- bankaccounts.Add(new Account(1001, 0));
                --
                -- */
    }
}
