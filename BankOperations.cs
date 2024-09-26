class BankOperations
{
    public Customer _currentCustomer { get; private set; }
    private List<Customer> _customers;

    public BankOperations(List<Customer> customers)
    {
        _customers = customers;
    }

    public bool Login(string name, string password)
    {
        _currentCustomer = _customers.FirstOrDefault(c =>
            !string.IsNullOrEmpty(c.Name)
            && !string.IsNullOrEmpty(name)
            && c.Name.ToLower() == name.ToLower()
            && c.Password == password
        );
        return _currentCustomer != null;
    }

    public void RemoveAccount()
    {
        if (Utilities.GetSpecificValidString("Är du säker på att du vill avregistrera dig? (j/n)"))
        {
            _customers.Remove(_currentCustomer);
            Console.WriteLine("Du har avregistrerat dig");
        }
        else
        {
            Console.WriteLine("Du har inte avregistrerat dig");
        }
    }

    public void Logout()
    {
        _currentCustomer = null;
    }

    public void Deposit()
    {
        Console.Clear();
        decimal deposit = Utilities.GetValidDecimalInput(
            "Ange belopp att sätta in: ",
            "Ogiltigt, försök igen"
        );
        foreach (var account in _currentCustomer.bankaccounts)
        {
            Console.WriteLine($"Kontonummer: {account._CustomerID}");
            Console.WriteLine($"Saldo: {Utilities.FormatCurrency(account._balance)}");
            Console.WriteLine("------------------");
        }
        int accountNumber = Utilities.GetValidIntInput(
            "Vilket konto vill du sätta in på? ange kontonummber: ",
            "felaktig input"
        );
        Account? selectedAccount = null;
        foreach (Account account in _currentCustomer.bankaccounts)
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

    public void Withdraw()
    {
        Console.Clear();
        foreach (var account in _currentCustomer.bankaccounts)
        {
            Console.WriteLine("------------------");
            Console.WriteLine($"Kontonummer: {account._CustomerID}");
            Console.WriteLine($"Saldo: {Utilities.FormatCurrency(account._balance)}");
            Console.WriteLine("------------------");
        }

        int accountNumber = Utilities.GetValidIntInput(
            "Vilket konto vill du hämta ut från? ange kontonummer: ",
            "felaktig input"
        );
        decimal withdraw = Utilities.GetValidDecimalInput(
            "Ange belopp att ta ut: ",
            "Ogiltigt, försök igen"
        );
        Account? selectedAccount = null;
        foreach (Account account in _currentCustomer.bankaccounts)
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
                $"Du tog ut {Utilities.FormatCurrency(withdraw)} från konto {accountNumber}."
            );
        }
        else
        {
            Console.WriteLine("Kontonummer hittades inte. Försök igen.");
        }
        Utilities.PressKeyToProceed();
    }

    public void CreateAccountPage()
    {
        _currentCustomer.CreateBankAccount("Vi har nu skapat ett konto med kontonummer: ");
        Utilities.PressKeyToProceed();
    }

    public void ShowBalance()
    {
        {
            foreach (var account in _currentCustomer.bankaccounts)
            {
                Console.WriteLine(
                    $"Konto {account._CustomerID} har ett saldo på {Utilities.FormatCurrency(account._balance)} kr."
                );
            }
        }
    }

    public void GetTransactions()
    {
        Console.Clear();
        if (_currentCustomer.bankaccounts.Count > 1)
        {
            Console.WriteLine("Välj ett konto för att visa transaktioner:");
            foreach (var account in _currentCustomer.bankaccounts)
            {
                Console.WriteLine($"Kontonummer: {account._CustomerID}");
            }

            int accountNumber = Utilities.GetValidIntInput(
                "Ange kontonummer för att se transaktioner: ",
                "Ogiltigt kontonummer."
            );
            Account? selectedAccount = null;
            foreach (Account account in _currentCustomer.bankaccounts)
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
        else if (_currentCustomer.bankaccounts.Count == 1)
        {
            Account singleAccount = _currentCustomer.bankaccounts[0];
            DisplayTransactions(singleAccount);
        }
        else
        {
            Console.WriteLine("Inga konton tillgängliga.");
        }
        Utilities.PressKeyToProceed();
    }

    public void DisplayTransactions(Account account)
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
        Console.WriteLine(
            $"Totala saldot på kontonummer: {account._CustomerID} är {Utilities.FormatCurrency(account._balance)} kr."
        );
        Console.ReadKey();
    }
}
