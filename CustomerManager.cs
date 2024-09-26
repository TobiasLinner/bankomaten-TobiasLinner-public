class CustomerManager
{
    private List<Customer> _customers;

    public CustomerManager(List<Customer> customers)
    {
        _customers = customers;
    }

    public void RegisterAccountHolder()
    {
        Console.WriteLine("---KONTOREGISTRERING---");
        Console.WriteLine("Ange ditt fullständiga namn:");
        string fullName = GetValidCreationFullName();
        string password = GetValidPassword("\nAnge önskat lösenord (4-20 tecken): ");
        Console.Clear();

        Console.WriteLine(
            $"Välkommen till denna bank {fullName}\nSkriv ner ditt lösenord ({password})."
        );
        GenerateCustomer(_customers, fullName, password);
    }

    static string GetValidPassword(string prompt)
    {
        string password;
        while (true)
        {
            Console.Write(prompt);
            password = Console.ReadLine() ?? string.Empty;
            if (password.Length >= 4 && password.Length <= 20)
            {
                return password;
            }

            Console.WriteLine("Ogiltigt lösenord");
        }
    }

    static string GetValidCreationFullName()
    {
        string fullName;
        while (true)
        {
            fullName = Console.ReadLine() ?? string.Empty;
            if (
                !string.IsNullOrWhiteSpace(fullName)
                && fullName.Contains(" ")
                && (!fullName.Any(char.IsDigit))
            )
            {
                return fullName;
            }
            else
            {
                Console.WriteLine("Ogiltigt namn. Du måste ange både för och efternamn.");
            }
        }
    }

    static void GenerateCustomer(List<Customer> customers, string name, string password)
    {
        Customer customer = new(name, password);
        customers.Add(customer);
    }
}
