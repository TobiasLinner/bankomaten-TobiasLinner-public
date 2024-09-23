public class Customer
{
    public string Name { get; set; }
    public string Password { get; set; }

    public List<Account> bankaccounts = new();

    public Customer(string name, string password)
    {
        Name = name;
        Password = password;
        bankaccounts.Add(new Account(1001));
    }

}

