class WritelineManager
{
    private List<Customer>? _customers;
    private BankOperations _bankOperations; // BankOperations för att hämta den aktuella kunden

    public WritelineManager(BankOperations bankOperations)
    {
        _bankOperations = bankOperations;
    }

    public void MenuMessage()
    {
        Customer currentCustomer = _bankOperations._currentCustomer;
        Console.WriteLine($"Välkommen {currentCustomer.Name}! \nVad vill du göra idag?");
        Console.WriteLine("Välj ett av följande menyval:");
    }

    public void MenuMessage2()
    {
        Customer currentCustomer = _bankOperations._currentCustomer;
        Console.WriteLine($"-----{currentCustomer.Name} bankkonto-----");
    }

    public int ShowMenuOptions(List<string> menuOptions)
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

    public List<string> LoggedInMenuList(bool loggedIn)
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
}
