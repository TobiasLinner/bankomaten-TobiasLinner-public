using System.Globalization;

internal class Program
{
    public static void Main(string[] args)
    {
        List<Account> Accounts =
        [
            new Account() { name = "Alva Andersson", pin = "1234" },
            new Account() { name = "Adam Andersson", pin = "1111" },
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
                hasWelcomed = MenuMessage(account.name, hasWelcomed);
                ShowLoggedInMenuOptions();
                if (int.TryParse(Console.ReadLine(), out int menuChoice))
                {
                    switch (menuChoice)
                    {
                        case 1:
                        {
                            Console.Clear();
                            decimal deposit = Utilities.GetValidDecimalInput(
                                "Ange belopp att sätta in: ",
                                "Ogiltigt, försök igen"
                            );
                            account.MoneyDeposit(deposit);

                            Utilities.PressKeyToProceed();
                            break;
                        }
                        case 2:
                        {
                            Console.Clear();
                            GetWithdrawInput("Ange belopp att ta ut: ", Accounts, index);
                            Utilities.PressKeyToProceed();
                            break;
                        }
                        case 3:
                        {
                            Console.WriteLine(
                                $"Ditt saldo är {Utilities.FormatCurrency(Accounts[index].MoneyBalance())}."
                            );
                            break;
                        }
                        case 4:
                        {
                            GetTransactions(Accounts, index);
                            break;
                        }
                        case 5:
                        {
                            Console.Clear();
                            Console.WriteLine("Loggar ut");
                            loggedIn = false;
                            break;
                        }
                        case 6:
                        {
                            string input;
                            do
                            {
                                Console.WriteLine(
                                    "Är du säker på att du vill avsluta ditt konto? (j/n)"
                                );
                                input = Console.ReadLine()?.ToLower() ?? string.Empty;
                                if (input == "j")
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
                                    loggedIn = false;
                                    Accounts[index].RemoveAccount(Accounts);
                                }
                                else
                                {
                                    Console.WriteLine("Antar att du inte var säker..\n");
                                    Utilities.PressKeyToProceed();
                                }
                            } while (String.IsNullOrWhiteSpace(input));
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
        int wrongentries = 0;
        while (wrongentries < 5)
        {
            string pinInput = GetValidPinCode("Ange korrekt pinkod: ");
            if (VerifyPinCode(accounts, pinInput, out int index))
            {
                return index;
            }

            wrongentries = HandleWrongPinEntries(wrongentries);
        }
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

    static void GetDepositInput(string prompt, List<Account> accounts, int index)
    {
        string input = "";
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal amount))
            {
                Console.Clear();
                accounts[index].MoneyDeposit(amount);
                Console.WriteLine($"Du satte in {Utilities.FormatCurrency(amount)}");
                break;
            }
            else
            {
                Console.WriteLine("Ogiltig inmatning, enbart siffror. Försök igen.");
            }
        } while (String.IsNullOrEmpty(input));
    }

    static void GetWithdrawInput(string prompt, List<Account> accounts, int index)
    {
        string input = "";
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal amount))
            {
                Console.Clear();
                if (amount > accounts[index].MoneyBalance())
                {
                    Console.WriteLine("Medges ej");
                }
                else
                {
                    accounts[index].MoneyWithdraw(amount);
                    Console.WriteLine($"Du tog ut {Utilities.FormatCurrency(amount)}");
                }
                break;
            }
            else
            {
                Console.WriteLine("Ogiltig inmatning, enbart siffror. Försök igen.");
            }
        } while (String.IsNullOrEmpty(input));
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

    static int HandleWrongPinEntries(int wrongEntries)
    {
        wrongEntries += 1;
        int maxEntries = 5;
        if (wrongEntries < maxEntries)
        {
            Console.Clear();
            Console.WriteLine(
                $"Felaktig PINkod. Du har försökt {wrongEntries} gånger av {maxEntries} möjliga försök."
            );
        }
        else
        {
            Console.WriteLine("Du har slagit fel pinkod för många gånger. Programmet avslutas.");
            Environment.Exit(0);
        }

        return wrongEntries;
    }

    static void CreateAccount(List<Account> accounts, string name, string pin)
    {
        Account bankAccount = new() { name = name, pin = pin };
        accounts.Add(bankAccount);
    }

    static bool MenuMessage(string name, bool hasWelcomed)
    {
        if (!hasWelcomed)
        {
            Console.WriteLine($"Välkommen {name}! \nVad vill du göra idag?");
            Console.WriteLine("Välj ett av följande menyval:");
        }
        else
        {
            Console.WriteLine($"-----{name} bankkonto-----");
        }
        return true;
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
