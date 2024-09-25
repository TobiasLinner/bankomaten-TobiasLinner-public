public class Customer
{
    public string Name { get; set; }
    public string Password { get; set; }
    public List<Account> bankaccounts = new();

    public Customer(string name, string password)
    {
        Name = name;
        Password = password;
        int accountsToCreate = 2;
        for (int i = 0; i < accountsToCreate; i++)
        {
            bankaccounts.Add(new Account(GenAccNumber(), 0));
        }
    }

    public void CreateAccount(string info)
    {
        int accNumberID = GenAccNumber();
        bankaccounts.Add(new Account(accNumberID, 0));

        Console.WriteLine($"{info}:  + {accNumberID}");
    }

    public int GenAccNumber()
    {
        return bankaccounts.Count() + 1001;
    }
}
