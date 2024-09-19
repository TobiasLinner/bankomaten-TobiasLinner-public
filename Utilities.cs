using System.Globalization;

class Utilities
{
    public static string FormatCurrency(decimal sum)
    {
        return String.Format(new CultureInfo("sv-SE"), "{0:C2}", sum);
    }

    public static void WriteLineColor(string input, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(input);
        Console.ResetColor();
    }

    public static void PressKeyToProceed()
    {
        Console.WriteLine("Tryck på valfri knapp för att gå vidare.");
        Console.ReadKey();
    }
}
