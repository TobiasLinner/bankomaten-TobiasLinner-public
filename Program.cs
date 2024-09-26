using System.Globalization;
using System.Net.NetworkInformation;

internal class Program
{
    public static void Main(string[] args)
    {
        List<Customer> customers = new List<Customer>();
        CustomerManager customerManager = new(customers);
        BankOperations bankSystem = new(customers);
        WritelineManager writelineManager = new(bankSystem);
        bool hasWelcomed = false;
        bool loggedIn = false;
        while (true)
        {
            while (!loggedIn)
            {
                int menuchoice = writelineManager.ShowMenuOptions(
                    writelineManager.LoggedInMenuList(loggedIn)
                );
                switch (menuchoice)
                {
                    case 1:
                        customerManager.RegisterAccountHolder();
                        break;
                    case 2:
                        Console.WriteLine("Ange ditt namn:");
                        string name = Console.ReadLine()?.ToLower() ?? string.Empty;
                        Console.WriteLine("Ange ditt lösenord:");
                        string password = Console.ReadLine() ?? string.Empty;

                        loggedIn = bankSystem.Login(name, password);
                        if (loggedIn)
                        {
                            Console.WriteLine("Inloggning lyckades.");
                        }
                        break;
                    case 3:
                        Environment.Exit(0);
                        break;
                }
            }
            while (loggedIn)
            {
                if (!hasWelcomed)
                {
                    writelineManager.MenuMessage();
                    hasWelcomed = true;
                }
                else
                {
                    writelineManager.MenuMessage2();
                }

                int menuChoice = writelineManager.ShowMenuOptions(
                    writelineManager.LoggedInMenuList(loggedIn)
                );
                if (menuChoice != -1)
                {
                    switch (menuChoice)
                    {
                        case 1:
                        {
                            bankSystem.Deposit();
                            break;
                        }
                        case 2:
                        {
                            bankSystem.Withdraw();
                            break;
                        }
                        case 3:
                        {
                            bankSystem.ShowBalance();
                            break;
                        }
                        case 4:
                        {
                            bankSystem.GetTransactions();
                            break;
                        }
                        case 5:
                            bankSystem.CreateAccountPage();
                            break;
                        case 6:
                        {
                            bankSystem.Logout();
                            break;
                        }
                        case 7:
                        {
                            bankSystem.RemoveAccount();
                            bankSystem.Logout();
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
}
