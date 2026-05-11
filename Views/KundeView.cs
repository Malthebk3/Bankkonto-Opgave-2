using Bankkonto_Opgave_2.Models;
using Bankkonto_Opgave_2.Services;

namespace Bankkonto_Opgave_2.Views;
public class KundeView(BankService service)
{
    private readonly BankService _service = service;
    private readonly SharedView sharedView = new(service);

    public void Start()
    {
        Kunde();
    }

    Kunde LoginKunde()
    {
        while (true)
        {
            Console.WriteLine("Skriv dit kunde ID for at logge på:");
            string? kundeId = Console.ReadLine();

            if (string.IsNullOrEmpty(kundeId))
            {
                Console.WriteLine("Kunde ID kan ikke være tomt. Prøv igen.");
                continue;
            }

            try
            {
                return _service.SelectKunde(kundeId);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    void Kunde()
    {
        Kunde kunde = LoginKunde();
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Du er logget på som: {kunde.Navn}");
            Console.WriteLine("Vælg:");
            Console.WriteLine("1. Se konti");
            Console.WriteLine("2. Se historik");
            Console.WriteLine("3. Hæv");
            Console.WriteLine("4. Indbetal");
            Console.WriteLine("5. Log af");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Clear();
                    SeKonti(kunde);
                    Console.WriteLine("Tryk på en tast for at fortsætte.");
                    Console.ReadKey();
                    break;
                case "2":
                    Console.Clear();
                    SeHistorik(kunde);
                    break;
                case "3":
                    Console.Clear();
                    Hæv(VælgKonto(kunde));
                    break;
                case "4":
                    Console.Clear();
                    Indbetal(VælgKonto(kunde));
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Ugyldigt Input");
                    break;
            }
        }
    }
    static void SeKonti(Kunde kunde)
    {
        Console.WriteLine("Her er dine Konti:");
        foreach (BankKonto konto in kunde.Konti)
        {
            Console.WriteLine($"Kontonummer: {konto.Kontonummer}, Konto-type: {konto.Type}, saldo: {konto.Saldo}");
        }
    }
    void SeHistorik(Kunde kunde)
    {
        Console.WriteLine("Her er din transaktionshistorik:");
        sharedView.Transaktionshistorik(kunde);
        Console.WriteLine();
        Console.WriteLine("Tryk på en tast for at fortsætte.");
        Console.ReadKey();
    }
    BankKonto VælgKonto(Kunde kunde)
    {
        while (true)
        {
            SeKonti(kunde);
            Console.WriteLine("Vælg konto");
            string? kontoNummer = Console.ReadLine();

            if (string.IsNullOrEmpty(kontoNummer))
            {
                Console.WriteLine("Kontonummer kan ikke være tomt. Prøv igen.");
                continue;
            }

            try
            {
                return _service.SelectKonto(kunde, kontoNummer);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    void Hæv(BankKonto konto)
    {
        Console.WriteLine("Indtast det beløb, du vil hæve:");
        if (double.TryParse(Console.ReadLine(), out double amount))
        {
            _service.Withdraw(konto, amount);
            Console.WriteLine("Hævning gennemført. Tryk på en tast for at fortsætte.");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Ugyldigt beløb");
        }
    }
    void Indbetal(BankKonto konto)
    {
        Console.WriteLine("Indtast det beløb, du vil indbetale:");
        if (double.TryParse(Console.ReadLine(), out double amount))
        {
            _service.Deposit(konto, amount);
            Console.WriteLine("Indbetaling gennemført. Tryk på en tast for at fortsætte.");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Ugyldigt beløb");
        }
    }
}