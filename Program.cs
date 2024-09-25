using System.Globalization;
using System.Net.NetworkInformation;

internal class Program
{
    public static void Main(string[] args)
    {
        List<Customer> customers = new List<Customer>();
        Customer customer1 = new Customer("Alva Andersson", "1234");
        customers.Add(customer1);

        bool hasWelcomed = false;
        bool loggedIn = false;
        int currentCustomerIndex = -1;
        while (true)
        {
            while (!loggedIn)
            {
                ShowLoggedOutMenuOptions();
                if (int.TryParse(Console.ReadLine(), out int firstMenuChoice))
                {
                    switch (firstMenuChoice)
                    {
                        case 1:
                            RegisterAccountHolder(customers);
                            break;
                        case 2:
                            currentCustomerIndex = AttemptLogin(customers);
                            System.Console.WriteLine(currentCustomerIndex);
                            if (currentCustomerIndex >= 0)
                            {
                                loggedIn = true;
                            }
                            break;
                        case 3:
                            Environment.Exit(0);
                            break;
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Du matade inte in en siffra mellan 1-3");
                }
            }
            while (loggedIn)
            {
                Customer currentCustomer = customers[currentCustomerIndex];
                if (!hasWelcomed)
                {
                    MenuMessage(currentCustomer.Name);
                    hasWelcomed = true;
                }
                else
                {
                    MenuMessage2(currentCustomer.Name);
                }

                ShowLoggedInMenuOptions();
                if (int.TryParse(Console.ReadLine(), out int menuChoice))
                {
                    switch (menuChoice)
                    {
                        case 1:
                        {
                            DepositPage(currentCustomer);
                            break;
                        }
                        case 2:
                        {
                            WithdrawPage(currentCustomer);
                            break;
                        }
                        case 3:
                        {
                            BalancePage(currentCustomer);
                            break;
                        }
                        case 4:
                        {
                            GetTransactions(currentCustomer);
                            break;
                        }
                        case 5:
                        {
                            loggedIn = LogoutPage();
                            break;
                        }
                        case 6:
                        {
                            RemoveAccountPage(customers, currentCustomer);
                            loggedIn = false;
                            break;
                        }
                        case 7:
                            Environment.Exit(0);
                            break;
                        default:
                        {
                            Console.WriteLine("Ogiltigt menyval.");
                            break;
                        }
                    }
                }
                else
                {
                    Console.WriteLine(
                        "Ajja bajja, det där var inte en siffra mellan 1-6. Prova igen!\n\n\n"
                    );
                }
            }
        }
    }

    private static void RemoveAccountPage(List<Customer> customers, Customer customer)
    {
        if (Utilities.GetSpecificValidString("Är du säker på att du vill avregistrera dig? (j/n)"))
        {
            customers.Remove(customer);
            Console.WriteLine("Du har avregistrerat dig");
        }
        else
        {
            Console.WriteLine("Du har inte avregistrerat dig");
        }
    }

    static bool LogoutPage()
    {
        bool loggedIn;
        Console.Clear();
        Console.WriteLine("Loggar ut");
        loggedIn = false;
        return loggedIn;
    }

    static void BalancePage(Customer customer)
    {
        foreach (var account in customer.bankaccounts)
        {
            Console.WriteLine(
                $"Konto {account.GetCustomerID()} har ett saldo på {Utilities.FormatCurrency(account.GetBalance())} kr."
            );
        }
    }

    static void WithdrawPage(Customer customer)
    {
        Console.Clear();
        decimal withdraw = Utilities.GetValidDecimalInput(
            "Ange belopp att ta ut: ",
            "Ogiltigt, försök igen"
        );
        foreach (var account in customer.bankaccounts)
        {
            Console.WriteLine("------------------");
            Console.WriteLine($"Kontonummer: {account.GetCustomerID()}");
            Console.WriteLine($"Saldo: {Utilities.FormatCurrency(account.GetBalance())}");
            Console.WriteLine("------------------");
        }

        int accountNumber = Utilities.GetValidIntInput(
            "Vilket konto vill du hämta ut från? ange kontonummer: ",
            "felaktig input"
        );
        Account selectedAccount = null;
        foreach (Account account in customer.bankaccounts)
        {
            if (account.GetCustomerID() == accountNumber)
            {
                selectedAccount = account;
                break;
            }
        }

        if (selectedAccount != null)
        {
            selectedAccount.MoneyWithdraw(withdraw);
            Console.WriteLine(
                $"Du satte in {Utilities.FormatCurrency(withdraw)} på konto {accountNumber}."
            );
        }
        else
        {
            Console.WriteLine("Kontonummer hittades inte. Försök igen.");
        }
        Utilities.PressKeyToProceed();
    }

    static void DepositPage(Customer customer)
    {
        Console.Clear();
        decimal deposit = Utilities.GetValidDecimalInput(
            "Ange belopp att sätta in: ",
            "Ogiltigt, försök igen"
        );
        foreach (var account in customer.bankaccounts)
        {
            Console.WriteLine($"Kontonummer: {account.GetCustomerID()}");
            Console.WriteLine($"Saldo: {Utilities.FormatCurrency(account.GetBalance())}");
            Console.WriteLine("------------------");
        }
        int accountNumber = Utilities.GetValidIntInput(
            "Vilket konto vill du sätta in på? ange kontonummber: ",
            "felaktig input"
        );
        Account selectedAccount = null;
        foreach (Account account in customer.bankaccounts)
        {
            if (account.GetCustomerID() == accountNumber)
            {
                selectedAccount = account;
                break;
            }
        }

        if (selectedAccount != null)
        {
            selectedAccount.MoneyDeposit(deposit);
            Console.WriteLine(
                $"Du satte in {Utilities.FormatCurrency(deposit)} på konto {accountNumber}."
            );
        }
        else
        {
            Console.WriteLine("Kontonummer hittades inte. Försök igen.");
        }

        Utilities.PressKeyToProceed();
    }

    private static int AttemptLogin(List<Customer> customers)
    {
        Console.WriteLine("Ange ditt namn:");
        string name = Console.ReadLine()?.ToLower() ?? string.Empty;
        Console.WriteLine("Ange ditt lösenord:");
        string password = Console.ReadLine() ?? string.Empty;

        for (int i = 0; i < customers.Count; i++)
        {
            if (customers[i].Name.ToLower() == name && customers[i].Password == password)
            {
                return i;
            }
        }

        Console.WriteLine("Ogiltigt namn eller lösenord.");
        return -1;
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

    static void RegisterAccountHolder(List<Customer> customers)
    {
        Console.WriteLine("---KONTOREGISTRERING---");
        Console.WriteLine("Ange ditt fullständiga namn:");
        string fullName = GetValidCreationFullName();
        string password = GetValidPassword("\nAnge önskat lösenord (4-20 tecken): ");
        Console.Clear();

        Console.WriteLine(
            $"Välkommen till denna bank {fullName}\nSkriv ner ditt lösenord ({password})."
        );
        CreateAccount(customers, fullName, password);
    }

    static void GetTransactions(Customer customer)
    {
        Console.Clear();
        if (customer.bankaccounts.Count > 1)
        {
            Console.WriteLine("Välj ett konto för att visa transaktioner:");
            foreach (var account in customer.bankaccounts)
            {
                Console.WriteLine($"Kontonummer: {account.GetCustomerID()}");
            }

            int accountNumber = Utilities.GetValidIntInput(
                "Ange kontonummer för att se transaktioner: ",
                "Ogiltigt kontonummer."
            );
            Account selectedAccount = null;
            foreach (Account account in customer.bankaccounts)
            {
                if (account.GetCustomerID() == accountNumber)
                {
                    selectedAccount = account;
                    break;
                }
            }
            if (selectedAccount != null)
            {
                DisplayTransactions(selectedAccount);
            }
            else
            {
                Console.WriteLine("Kontonummer hittades inte.");
            }
        }
        else if (customer.bankaccounts.Count == 1)
        {
            // Om kunden bara har ett konto, visa dess transaktioner direkt
            Account singleAccount = customer.bankaccounts[0];
            DisplayTransactions(singleAccount);
        }
        else
        {
            Console.WriteLine("Inga konton tillgängliga.");
        }
        Utilities.PressKeyToProceed();
    }

    static void DisplayTransactions(Account account)
    {
        Console.Clear();
        Console.WriteLine("      TRANSAKTIONER\t\t  KLOCKSLAG");

        foreach (Transaction transaction in account.Transactions)
        {
            if (transaction.Amount > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(
                    $"|\t{Utilities.FormatCurrency(transaction.Amount)} \t|\t({transaction.TransactionTime})\t|"
                );
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(
                    $"|\t{Utilities.FormatCurrency(transaction.Amount)} \t|\t({transaction.TransactionTime})\t|"
                );
                Console.ResetColor();
            }
        }
        Console.ReadKey();
    }

    static void CreateAccount(List<Customer> customers, string name, string password)
    {
        Customer customer = new(name, password);
        customers.Add(customer);
    }

    static void MenuMessage(string name)
    {
        Console.WriteLine($"Välkommen {name}! \nVad vill du göra idag?");
        Console.WriteLine("Välj ett av följande menyval:");
    }

    static void MenuMessage2(string name)
    {
        Console.WriteLine($"-----{name} bankkonto-----");
    }

    static void ShowLoggedInMenuOptions()
    {
        Console.WriteLine("1. Sätta in pengar");
        Console.WriteLine("2. Ta ut pengar");
        Console.WriteLine("3. Saldokontroll");
        Console.WriteLine("4. Visa senaste kontoutdrag");
        Console.WriteLine("5. Logga ut");
        Console.WriteLine("6. Avveckla mitt bankkonto");
        Console.WriteLine("7. Stäng ned programmet");
        Console.Write(">");
    }

    static void ShowLoggedOutMenuOptions()
    {
        Console.WriteLine("Välj ett av följande alternativ");
        Console.WriteLine("1. Starta upp bankkonto");
        Console.WriteLine("2. Logga in på befintligt konto");
        Console.WriteLine("3. Stäng ned programmet");
        Console.Write(">");
    }
}
