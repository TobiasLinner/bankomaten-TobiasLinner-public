using System.Drawing;
using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        List<List<object>> accounts = new List<List<object>>()
        {
            new List<object> { "Adam Andersson", "9619", 10034590m },
            new List<object> { "Alva Andersson", "1234", 12390m },
        };
        bool hasWelcomed = false;
        bool atFirstMenu = true;
        bool loggedIn = false;
        int wrongEntries = 0;
        int maxEntries = 5;
        while (!loggedIn)
        {
            while (atFirstMenu)
            {
                ShowLoggedOutMenuOptions();
                if (int.TryParse(Console.ReadLine(), out int firstMenuChoice))
                {
                    switch (firstMenuChoice)
                    {
                        case 1:
                            RegisterAccountHolder(accounts);
                            break;
                        case 2:
                            atFirstMenu = false;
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
            bool gotoSecondMenu = false;

            string pinInput = GetValidPinCode("Ange korrekt pinkod: ");
            if (VerifyPinCode(accounts, pinInput, out int index))
            {
                loggedIn = true;
                gotoSecondMenu = true;
            }
            else
            {
                wrongEntries = HandleWrongPinEntries(wrongEntries, maxEntries);
            }

            while (gotoSecondMenu)
            {
                decimal balance = (decimal)accounts[index][2];
                string name = (string)accounts[index][0];
                hasWelcomed = MenuMessage(name, hasWelcomed);
                ShowLoggedInMenuOptions();

                if (int.TryParse(Console.ReadLine(), out int menuChoice))
                {
                    switch (menuChoice)
                    {
                        case 1:
                        {
                            Console.Clear();
                            bool insideCase1 = true;
                            while (insideCase1)
                            {
                                balance = GetDepositInput(
                                    "Ange summa att sätta in. Endast siffror. (X för att återvända till menyn.)",
                                    balance
                                );
                                accounts[index][2] = balance;
                                insideCase1 = false;
                            }
                            break;
                        }
                        case 2:
                        {
                            Console.Clear();
                            bool insideCase2 = true;
                            while (insideCase2)
                            {
                                balance = GetWithdrawInput(
                                    "Ange summa att ta ut. Endast siffror. (Mata in X för att återvända till menyn.)",
                                    balance
                                );
                                accounts[index][2] = balance;
                                insideCase2 = false;
                            }
                            break;
                        }
                        case 3:
                        {
                            Console.WriteLine(
                                $"Ditt saldo är {FormatCurrency(GetBalance(accounts, index, balance))}."
                            );
                            break;
                        }
                        case 4:
                        {
                            Console.Clear();
                            Console.WriteLine("Loggar ut");
                            loggedIn = false;
                            gotoSecondMenu = false;
                            atFirstMenu = true;
                            break;
                        }
                        case 5:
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
                                    RemoveAccount(accounts, index);
                                    loggedIn = false;
                                    gotoSecondMenu = false;
                                    atFirstMenu = true;
                                }
                                else if (input == "n")
                                {
                                    Console.WriteLine(
                                        "Tack för att du stannar!\nTryck på valfri knapp för att återvända"
                                    );
                                    Console.ReadKey();
                                }
                                else
                                {
                                    Console.WriteLine(
                                        "Felaktig input, antar att du inte var säker..\nTryck på valfri knapp för att återvända"
                                    );
                                    Console.ReadKey();
                                }
                            } while (String.IsNullOrWhiteSpace(input));
                            break;
                        }
                        case 6:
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

    static void RemoveAccount(List<List<object>> accounts, int index)
    {
        decimal balance = (decimal)accounts[index][2];
        if (balance != 0)
        {
            Console.WriteLine(
                $"Tack för ditt sammarbete hittills, här får du en värdeavi med kvarvarande {FormatCurrency(balance)} som du hade kvar på kontot"
            );
        }
        else
        {
            Console.WriteLine("Tack för din tid hos oss");
        }
        accounts.RemoveAt(index);
    }

    static bool VerifyPinCode(List<List<object>> accounts, string pinInput, out int index)
    {
        for (int i = 0; i < accounts.Count; i++)
        {
            if ((string)accounts[i][1] == pinInput)
            {
                index = i;
                Console.Clear();
                return true;
            }
        }
        index = -1;
        return false;
    }

    static decimal GetDepositInput(string prompt, decimal balance)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string input = Console.ReadLine()?.ToLower() ?? string.Empty;

            if (input == "x")
            {
                Console.WriteLine("Återvänder till menyn.");
                break;
            }
            else if (decimal.TryParse(input, out decimal amount))
            {
                Console.Clear();
                balance = DepositMoney(balance, amount);
                break;
            }
            else
            {
                Console.WriteLine("Ogiltig inmatning. Försök igen.");
            }

            Console.WriteLine("Tryck på valfri knapp för att återvända.");
            Console.ReadKey();
        }

        return balance;
    }

    static string GetValidPinCode(string prompt)
    {
        string pinCode;
        while (true)
        {
            Console.Write(prompt);
            pinCode = Console.ReadLine() ?? string.Empty;
            if (
                !string.IsNullOrWhiteSpace(pinCode)
                && pinCode.All(char.IsDigit)
                && pinCode.Length == 4
            )
            {
                return pinCode;
            }
            else
            {
                Console.WriteLine("Ogiltig pinkod");
            }
        }
    }

    static decimal GetWithdrawInput(string prompt, decimal balance)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string input = Console.ReadLine()?.ToLower() ?? string.Empty;

            if (input == "x")
            {
                Console.WriteLine("Återvänder till menyn.");
                break;
            }
            else if (decimal.TryParse(input, out decimal amount))
            {
                Console.Clear();
                balance = WithdrawMoney(balance, amount);
                break;
            }
            else
            {
                Console.WriteLine("Ogiltig inmatning. Försök igen.");
            }

            Console.WriteLine("Tryck på valfri knapp för att återvända.");
            Console.ReadKey();
        }

        return balance;
    }

    static string FormatCurrency(decimal balance)
    {
        return String.Format(new CultureInfo("sv-SE"), "{0:C2}", balance);
    }

    static decimal GetValidDeposit()
    {
        decimal deposit = 0;
        while (true)
        {
            if (!decimal.TryParse(Console.ReadLine(), out deposit))
            {
                Console.WriteLine("Ogiltigt belopp, ange enbart siffror");
            }
            else
            {
                return deposit;
            }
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

    static void RegisterAccountHolder(List<List<object>> accounts)
    {
        Console.WriteLine("---KONTOREGISTRERING---");
        Console.WriteLine("Ange ditt fullständiga namn:");
        string fullName = GetValidCreationFullName();
        string pinCode = GetValidPinCode("\nAnge önskad pinkod (fyra siffror): ");
        Console.WriteLine(
            "Hur mycket riksdaler vill du sätta in på ditt nya konto? om inget - Ange 0."
        );
        Console.Write("SEK: ");
        decimal deposit = GetValidDeposit();
        Console.Clear();

        Console.WriteLine(
            $"Välkommen till denna bank {fullName}\nSkriv ner din pinkod ({pinCode}).\nDitt nuvarande saldo är: {FormatCurrency(deposit)}"
        );
        CreateAccount(accounts, fullName, pinCode, deposit);
    }

    static int HandleWrongPinEntries(int wrongEntries, int maxEntries)
    {
        if (wrongEntries < maxEntries)
        {
            wrongEntries += 1;
            Console.Clear();
            Console.WriteLine("Felaktig PINkod. Försök igen.");
            Console.WriteLine(
                $"Du har försökt {wrongEntries} gånger av {maxEntries} möjliga försök."
            );
        }
        else
        {
            Console.WriteLine("Du har slagit fel pinkod för många gånger. Programmet avslutas.");
            Environment.Exit(0);
        }

        return wrongEntries;
    }

    static void CreateAccount(List<List<object>> accounts, string name, string pin, decimal deposit)
    {
        accounts.Add(new List<object> { name, pin, deposit });
    }

    static decimal DepositMoney(decimal balance, decimal deposit)
    {
        balance += deposit;
        Console.WriteLine($"Du satte in {FormatCurrency(deposit)} på ditt konto.");
        return balance;
    }

    static decimal WithdrawMoney(decimal balance, decimal withdraw)
    {
        if (withdraw <= balance)
        {
            Console.Clear();
            balance -= withdraw;
            Console.WriteLine($"Du tog ut {FormatCurrency(withdraw)} från ditt konto.");
        }
        else
        {
            Console.WriteLine("Medges ej. För lite pengar på kontot.");
        }
        return balance;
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

    static decimal GetBalance(List<List<object>> accounts, int index, decimal balance)
    {
        return (decimal)accounts[index][2];
    }

    static void ShowLoggedInMenuOptions()
    {
        Console.WriteLine("1. Sätta in pengar");
        Console.WriteLine("2. Ta ut pengar");
        Console.WriteLine("3. Saldokontroll");
        Console.WriteLine("4. Logga ut");
        Console.WriteLine("5. Avveckla mitt bankkonto");
        Console.WriteLine("6. Stäng ned programmet");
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
