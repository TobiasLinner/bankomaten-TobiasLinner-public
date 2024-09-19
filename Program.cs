using System.Globalization;

internal class Program
{
    public static void Main(string[] args)
    {
        List<Account> Accounts =
        [
            new Account() { name = "Alva Andersson", pin = "1234" },
            new Account() { name = "Adam Andersson", pin = "1111" },
            new Account() { name = "Lucas Lindkvist", pin = "9619" },
        ];

        bool hasWelcomed = false;
        bool loggedIn = false;
        int index = -1;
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
                            RegisterAccountHolder(Accounts);
                            break;
                        case 2:
                            index = AttemptLogin(Accounts);
                            if (index >= 0)
                            {
                                loggedIn = true;
                            }
                            break;
                        case 42:
                            Generate10Accounts(Accounts);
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
                Account account = Accounts[index];
                if (!hasWelcomed)
                {
                    MenuMessage(account.name);
                    hasWelcomed = true;
                }
                else
                {
                    MenuMessage2(account.name);
                }

                ShowLoggedInMenuOptions();
                if (int.TryParse(Console.ReadLine(), out int menuChoice))
                {
                    switch (menuChoice)
                    {
                        case 1:
                        {
                            DepositPage(account);
                            break;
                        }
                        case 2:
                        {
                            WithdrawPage(account);
                            break;
                        }
                        case 3:
                        {
                            BalancePage(account);
                            break;
                        }
                        case 4:
                        {
                            GetTransactions(Accounts, index);
                            break;
                        }
                        case 5:
                        {
                            loggedIn = LogoutPage();
                            break;
                        }
                        case 6:
                        {
                            RemoveAccountPage(Accounts, account);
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

    private static void RemoveAccountPage(List<Account> Accounts, Account account)
    {
        if (
            Utilities.GetSpecificValidString("Är du säker på att du vill avsluta ditt konto? (j/n)")
        )
        {
            if (account.MoneyBalance() > 0)
            {
                Console.WriteLine(
                    $"Tack för ditt sammarbete hittills, här får du en värdeavi med kvarvarande {Utilities.FormatCurrency(account.MoneyBalance())} som du hade kvar på kontot"
                );
            }
            else
            {
                Console.WriteLine("Tack för din tid hos oss");
            }
            account.RemoveAccount(Accounts);
        }
        else
        {
            Console.WriteLine("Antar att du inte var säker..\n");
            Utilities.PressKeyToProceed();
        }
    }

    private static bool LogoutPage()
    {
        bool loggedIn;
        Console.Clear();
        Console.WriteLine("Loggar ut");
        loggedIn = false;
        return loggedIn;
    }

    private static void BalancePage(Account account)
    {
        Console.WriteLine($"Ditt saldo är {Utilities.FormatCurrency(account.MoneyBalance())}.");
    }

    private static void WithdrawPage(Account account)
    {
        Console.Clear();
        decimal withdraw = Utilities.GetValidDecimalInput(
            "Ange belopp att ta ut: ",
            "Ogiltigt, försök igen"
        );
        account.MoneyWithdraw(withdraw);
        Console.WriteLine($"Du tog ut {Utilities.FormatCurrency(withdraw)}");
        Utilities.PressKeyToProceed();
    }

    private static void DepositPage(Account account)
    {
        Console.Clear();
        decimal deposit = Utilities.GetValidDecimalInput(
            "Ange belopp att sätta in: ",
            "Ogiltigt, försök igen"
        );
        account.MoneyDeposit(deposit);
        Console.WriteLine($"Du satte in {Utilities.FormatCurrency(deposit)}");
        Utilities.PressKeyToProceed();
    }

    static void Generate10Accounts(List<Account> accounts)
    {
        for (int i = 1; i <= 10; i++)
        {
            Account bankAccount = new Account
            {
                name = "Bubba" + i,
                pin = Random.Shared.Next(1000, 9999).ToString(),
            };
            accounts.Add(bankAccount);
            bankAccount.MoneyDeposit(Random.Shared.Next(1000, 100000));

            Console.WriteLine(
                $"Skapade ett konto till {bankAccount.name} med ett saldo på {Utilities.FormatCurrency(bankAccount.MoneyBalance())} med pinkod {bankAccount.pin}"
            );
        }
    }

    static int AttemptLogin(List<Account> accounts)
    {
        for (int wrongEntries = 0; wrongEntries < 5; wrongEntries++)
        {
            string pinInput = GetValidPinCode("Ange korrekt pinkod: ");
            if (VerifyPinCode(accounts, pinInput, out int index))
            {
                return index;
            }

            Console.Clear();
            Console.WriteLine($"Felaktig PIN-kod. Du har {wrongEntries + 1} av 5 försök kvar.");
        }

        Console.WriteLine("Du har slagit fel PIN-kod för många gånger. Programmet avslutas.");
        Environment.Exit(0);
        return -1;
    }

    static bool VerifyPinCode(List<Account> accounts, string pinInput, out int index)
    {
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].pin == pinInput)
            {
                index = i;
                Console.Clear();
                return true;
            }
        }
        index = -1;
        return false;
    }

    static string GetValidPinCode(string prompt)
    {
        string pinCode;
        while (true)
        {
            Console.Write(prompt);
            pinCode = Console.ReadLine() ?? string.Empty;
            if (pinCode.Length == 4 && pinCode.All(char.IsDigit))
            {
                return pinCode;
            }

            Console.WriteLine("Ogiltig pinkod");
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

    static void RegisterAccountHolder(List<Account> accounts)
    {
        Console.WriteLine("---KONTOREGISTRERING---");
        Console.WriteLine("Ange ditt fullständiga namn:");
        string fullName = GetValidCreationFullName();
        string pinCode = GetValidPinCode("\nAnge önskad pinkod (fyra siffror): ");
        Console.Clear();

        Console.WriteLine(
            $"Välkommen till denna bank {fullName}\nSkriv ner din pinkod ({pinCode})."
        );
        CreateAccount(accounts, fullName, pinCode);
    }

    static void GetTransactions(List<Account> accounts, int index)
    {
        Console.Clear();
        Console.WriteLine("      TRANSAKTIONER\t\t  KLOCKSLAG");
        foreach (Transaction transaction in accounts[index].Transactions)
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

    static void CreateAccount(List<Account> accounts, string name, string pin)
    {
        Account bankAccount = new() { name = name, pin = pin };
        accounts.Add(bankAccount);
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
        Console.WriteLine("42. BONUSALTERNATIV - Skapa 10 konton med slumpad balans");
        Console.Write(">");
    }
}
