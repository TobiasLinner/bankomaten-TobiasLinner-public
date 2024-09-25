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
                int menuchoice = ShowMenuOptions(LoggedInMenuList(loggedIn));
                switch (menuchoice)
                {
                    case 1:
                        RegisterAccountHolder(customers);
                        break;
                    case 2:
                        currentCustomerIndex = AttemptLogin(customers);
                        Console.WriteLine(currentCustomerIndex);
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

                int menuChoice = ShowMenuOptions(LoggedInMenuList(loggedIn));
                if (menuChoice != -1)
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
                            CreateAccountPage(currentCustomer);
                            break;
                        case 6:
                        {
                            loggedIn = LogoutPage();
                            break;
                        }
                        case 7:
                        {
                            RemoveAccountPage(customers, currentCustomer);
                            loggedIn = false;
                            break;
                        }
                        case 8:
                            Environment.Exit(0);
                            break;
                        default:
                        {
                            Console.WriteLine("Ogiltigt menyval.");
                            break;
                        }
                    }
                }
            }
        }
    }

    private static void CreateAccountPage(Customer currentCustomer)
    {
        currentCustomer.CreateAccount("Vi har nu skapat ett konto med kontonummer: ");
        Utilities.PressKeyToProceed();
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
                $"Konto {account._CustomerID} har ett saldo på {Utilities.FormatCurrency(account._Balance)} kr."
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
            Console.WriteLine($"Kontonummer: {account._CustomerID}");
            Console.WriteLine($"Saldo: {Utilities.FormatCurrency(account._Balance)}");
            Console.WriteLine("------------------");
        }

        int accountNumber = Utilities.GetValidIntInput(
            "Vilket konto vill du hämta ut från? ange kontonummer: ",
            "felaktig input"
        );
        Account? selectedAccount = null;
        foreach (Account account in customer.bankaccounts)
        {
            if (account._CustomerID == accountNumber)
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
            Console.WriteLine($"Kontonummer: {account._CustomerID}");
            Console.WriteLine($"Saldo: {Utilities.FormatCurrency(account._Balance)}");
            Console.WriteLine("------------------");
        }
        int accountNumber = Utilities.GetValidIntInput(
            "Vilket konto vill du sätta in på? ange kontonummber: ",
            "felaktig input"
        );
        Account? selectedAccount = null;
        foreach (Account account in customer.bankaccounts)
        {
            if (account._CustomerID == accountNumber)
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
        GenerateCustomer(customers, fullName, password);
    }

    static void GetTransactions(Customer customer)
    {
        Console.Clear();
        if (customer.bankaccounts.Count > 1)
        {
            Console.WriteLine("Välj ett konto för att visa transaktioner:");
            foreach (var account in customer.bankaccounts)
            {
                Console.WriteLine($"Kontonummer: {account._CustomerID}");
            }

            int accountNumber = Utilities.GetValidIntInput(
                "Ange kontonummer för att se transaktioner: ",
                "Ogiltigt kontonummer."
            );
            Account? selectedAccount = null;
            foreach (Account account in customer.bankaccounts)
            {
                if (account._CustomerID == accountNumber)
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

    static void GenerateCustomer(List<Customer> customers, string name, string password)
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

    static int ShowMenuOptions(List<string> menuOptions)
    {
        for (int i = 0; i < menuOptions.Count(); i++)
        {
            Console.WriteLine($"{i + 1}. {menuOptions[i]}");
        }
        if (int.TryParse(Console.ReadLine(), out int optionIndex))
        {
            if (optionIndex > menuOptions.Count | optionIndex < 1)
            {
                Console.WriteLine(
                    $"Det där var inte ett giltigt menyval. Ange val mellan 1 och {menuOptions.Count}"
                );
                return -1;
            }
        }
        Console.Write(">");
        return optionIndex;
    }

    static List<string> LoggedInMenuList(bool loggedIn)
    {
        List<string> LoggedInMenuList =
            new()
            {
                "Sätta in pengar", // 1
                "Ta ut pengar", //2
                "Saldokontroll", //3
                "Visa senaste kontoutdrag", //4
                "Öppna ett till konto", //5
                "Avveckla bankkonto", //6
                "Logga ut", //7
                "Stäng ner programmet", //8
            };

        List<string> LoggedOutMenuList =
            new()
            {
                "Starta upp bankkonto",
                "Logga in på beftintligt konto",
                "Stäng ned programmet",
            };
        if (loggedIn)
        {
            return LoggedInMenuList;
        }
        else
            return LoggedOutMenuList;
    }

    /*     static void ShowLoggedOutMenuOptions()
        {
            Console.WriteLine("Välj ett av följande alternativ");
            Console.WriteLine("1. Starta upp bankkonto");
            Console.WriteLine("2. Logga in på befintligt konto");
            Console.WriteLine("3. Stäng ned programmet");
            Console.Write(">");
        } */
}
