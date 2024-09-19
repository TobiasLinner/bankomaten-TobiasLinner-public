using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Globalization;

public class BankAccount
{
    public string Name { get; set; }
    public string Pin { get; set; }
    public decimal Balance { get; set; }

    public List<decimal> Transactions = new();
}

internal class Program
{
    public static void Main(string[] args)
    {
        List<BankAccount> Accounts =
        [
            new BankAccount()
            {
                Name = "Alva Andersson",
                Pin = "1234",
                Balance = 100m,
                Transactions = [100, -200, -30],
            },
            new BankAccount()
            {
                Name = "Adam Andersson",
                Pin = "1111",
                Balance = 103232320m,
            },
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
                decimal balance = Accounts[index].Balance;
                string name = Accounts[index].Name;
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
                                    Accounts,
                                    index
                                );
                                Accounts[index].Balance = balance;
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
                                    Accounts,
                                    index
                                );
                                Accounts[index].Balance = balance;
                                insideCase2 = false;
                            }
                            break;
                        }
                        case 3:
                        {
                            Console.WriteLine(
                                $"Ditt saldo är {FormatCurrency(GetBalance(Accounts, index, balance))}."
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
                                    RemoveAccount(Accounts, index);
                                    loggedIn = false;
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

    static int AttemptLogin(List<BankAccount> accounts)
    {
        int wrongentries = 0;
        string pinInput = GetValidPinCode("Ange korrekt pinkod: ");
        if (VerifyPinCode(accounts, pinInput, out int index))
        {
            return index;
        }
        else
        {
            HandleWrongPinEntries(wrongentries);
        }
        return index - 1;
    }

    static void RemoveAccount(List<BankAccount> accounts, int index)
    {
        decimal balance = accounts[index].Balance;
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

    static bool VerifyPinCode(List<BankAccount> accounts, string pinInput, out int index)
    {
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Pin == pinInput)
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

    /*  static decimal GetWithdrawInput(string prompt, decimal balance, out decimal amount)
     {
         amount = 0;
         while (true)
         {
             Console.WriteLine(prompt);
             string input = Console.ReadLine()?.ToLower() ?? string.Empty;
 
             if (input == "x")
             {
                 Console.WriteLine("Återvänder till menyn.");
                 break;
             }
             else if (decimal.TryParse(input, out amount))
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
     } */
    static decimal GetDepositInput(string prompt, List<BankAccount> accounts, int index)
    {
        decimal balance = accounts[index].Balance;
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
                accounts[index].Transactions.Add(amount);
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

    static decimal GetWithdrawInput(string prompt, List<BankAccount> accounts, int index)
    {
        decimal balance = accounts[index].Balance;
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
                accounts[index].Transactions.Add(-amount);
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

    static void RegisterAccountHolder(List<BankAccount> accounts)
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

    static void GetTransactions(List<BankAccount> accounts, int index)
    {
        Console.Clear();
        foreach (decimal transaction in accounts[index].Transactions)
        {
            if (transaction > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(FormatCurrency(transaction));
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(FormatCurrency(transaction));
                Console.ResetColor();
            }
        }
        Console.ReadKey();
    }

    static int HandleWrongPinEntries(int wrongEntries)
    {
        int maxEntries = 5;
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

    static void CreateAccount(List<BankAccount> accounts, string name, string pin, decimal deposit)
    {
        BankAccount bankAccount = new BankAccount
        {
            Name = name,
            Pin = pin,
            Balance = deposit,
        };
        accounts.Add(bankAccount);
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

    static decimal GetBalance(List<BankAccount> accounts, int index, decimal balance)
    {
        return accounts[index].Balance;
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
