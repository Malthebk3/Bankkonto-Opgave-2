using Bankkonto_Opgave_2.Models;
using Bankkonto_Opgave_2.Services;

namespace Bankkonto_Opgave_2.Views;
public class AdminView(BankService service)
{
    private readonly BankService _service = service;
    private readonly SharedView sharedView = new(service);


    public void Start()
    {
        Administrator();
    }

    void Administrator()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Vælg:");
            Console.WriteLine("1. Opret Kunde");
            Console.WriteLine("2. Opret Konto");
            Console.WriteLine("3. Se Kunde Info");
            Console.WriteLine("4. Se alle Kunder");
            Console.WriteLine("5. Se alle Kunder + Konti");
            Console.WriteLine("6. Anvend årlige renter");
            Console.WriteLine("7. Log af");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Clear();
                    OpretKunde();
                    break;
                case "2":
                    Console.Clear();
                    OpretKonto(VælgKunde());
                    break;
                case "3":
                    Console.Clear();
                    VisInfo(VælgKunde());
                    break;
                case "4":
                    Console.Clear();
                    PrintKunder();
                    Console.ReadKey();
                    break;
                case "5":
                    Console.Clear();
                    PrintAll();
                    Console.ReadKey();
                    break;
                case "6":
                    Console.Clear();
                    _service.AnvendÅrligeRenter();
                    Console.WriteLine("Årlige renter anvendt på alle konti.");
                    Console.WriteLine("Tryk på en tast for at fortsætte.");
                    Console.ReadKey();
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("Ugyldigt Input");
                    break;
            }
        }
    }
    Kunde VælgKunde()
    {
        while (true)
        {
            PrintKunder();
            Console.WriteLine("Indtast kunde ID:");
            string? kundeId = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(kundeId))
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
    void OpretKunde()
    {
        string validatedType = "";
    
        while (true)
        {
            Console.WriteLine("Indtast kunde-type (senior, fordel eller normal):");
            string? input = Console.ReadLine();
            string type = input?.ToLower() ?? string.Empty;
            
            if (type is "senior" or "fordel" or "normal")
            {
                validatedType = type;
                break;
            }
            Console.WriteLine("Ugyldigt kunde-type. Prøv igen.");
        }

        while (true)
        {
            Console.WriteLine("Indtast navn:");
            string? navn = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(navn))
            {
                Console.WriteLine("Navn kan ikke være tomt. Prøv igen.");
                continue;
            }

            try
            {
                _service.OpretKunde(navn, validatedType);
                Console.WriteLine("Kunde oprettet succesfuldt.");
                Console.WriteLine("Tryk på en tast for at fortsætte.");
                Console.ReadKey();
                return;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }       
    }
    void OpretKonto(Kunde kunde)
    {
        string validatedType = "";
    
        while (true)
        {
            Console.WriteLine("Indtast konto-type (opsparing eller løn):");
            string? input = Console.ReadLine();
            string type = input?.ToLower() ?? string.Empty;
            
            if (type is "opsparing" or "løn")
            {
                validatedType = type;
                break;
            }
            Console.WriteLine("Ugyldigt konto-type. Prøv igen.");
        }
        while (true)
        {
            Console.WriteLine("Indtast start saldo:");
            string? input = Console.ReadLine();
            if (double.TryParse(input, out double startSaldo))
            {
                try
                {
                    _service.OpretKonto(kunde, validatedType, startSaldo);
                    Console.WriteLine("Konto oprettet succesfuldt.");
                    Console.WriteLine("Tryk på en tast for at fortsætte.");
                    Console.ReadKey();
                    return;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;
            }
            Console.WriteLine("Ugyldigt beløb. Prøv igen.");
        }
    }
    public void PrintKunder()
    {
        foreach (Kunde kunde in _service.kunder)
        {
            Console.WriteLine($"Kunde ID: {kunde.KundeId}, Navn: {kunde.Navn}");
        }
    }
    public void PrintAll()
    {
        foreach (Kunde kunde in _service.kunder)
        {
            Console.WriteLine($"Kunde ID: {kunde.KundeId}, Navn: {kunde.Navn}");
            foreach(BankKonto konto in kunde.Konti)
            {
                Console.WriteLine($"Kontonummer: {konto.Kontonummer}, Konto-type: {konto.Type}, saldo: {konto.Saldo}");
            }
        }
    }
    public void VisInfo(Kunde kunde)
    {
        Console.Clear();
        Console.WriteLine($"Her er alt information om {kunde.Navn}:");
        Console.WriteLine($"Kunde ID: {kunde.KundeId}");
        Console.WriteLine($"Rente bonus: {kunde.GetRenteBonus()}");
        Console.WriteLine("Konti:");
        sharedView.Transaktionshistorik(kunde);
        Console.WriteLine();
        Console.WriteLine("Tryk på en tast for at fortsætte.");
        Console.ReadKey();
    }
}