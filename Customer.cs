public class Customer
{
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<Account> bankaccounts = new();

    public Customer(string name, string password)
    {
        Name = name;
        Password = password;
        int accountsToCreate = 2;
        for (int i = 0; i < accountsToCreate; i++)
        {
            bankaccounts.Add(new Account(bankaccounts.Count + 1001, 0));
        }
    }

    public void CreateBankAccount(string info)
    {
        int accNumberID = GenAccNumber();
        bankaccounts.Add(new Account(accNumberID, 0));

        Console.WriteLine($"{info}{accNumberID}");
    }

    public int GenAccNumber()
    {
        return bankaccounts.Count() + 1001;
    }
}
