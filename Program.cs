using System.Net.NetworkInformation;

public static class Program
{
    static BankService service = new BankService();
    public static void Main(string[] args)
    {
        Kunde kunde = service.OpretKunde("Jens Jensen", "normal");
        BankKonto løn1 = service.OpretKonto(kunde, "løn", 1000);
        BankKonto opsparing1 = service.OpretKonto(kunde, "opsparing", 10000);
        //Operator overload
        løn1 += 500;
        opsparing1 -= 5000;

        Kunde kunde2 = service.OpretKunde("Hans Hansen", "normal");
        BankKonto løn2 = service.OpretKonto(kunde2, "løn", 5000);
        BankKonto opsparing2 = service.OpretKonto(kunde2, "opsparing", 50000);
        //Method overload
        service.Deposit(kunde2, løn2.Kontonummer, 500);

        while (true)
        {
            Console.WriteLine("Vil du logge på som kunde eller som administrator?");
            Console.WriteLine("1. Kunde");
            Console.WriteLine("2. Administrator");
            Console.WriteLine("3. Luk programmet.");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Kunde();
                    break;
                case "2":
                    Administrator();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Ugyldigt Input");
                    break;
            }
        }
    }
    static Kunde LoginKunde()
    {
        while (true)
        {
            Console.WriteLine("Skriv dit kunde ID for at logge på:");
            string kundeId = Console.ReadLine();
            try
            {
                return service.SelectKunde(kundeId);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    static void Kunde()
    {
        Kunde kunde = LoginKunde();
        while (true)
        {
            Console.WriteLine($"Du er logget på som: {kunde.Navn}");
            Console.WriteLine("Vælg:");
            Console.WriteLine("1. Se konti");
            Console.WriteLine("2. Hæv");
            Console.WriteLine("3. Indbetal");
            Console.WriteLine("4. Log af");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    SeKonti(kunde);
                    break;
                case "2":
                    Hæv(VælgKonto(kunde));
                    break;
                case "3":
                    Indbetal(VælgKonto(kunde));
                    break;
                case "4":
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
    static BankKonto VælgKonto(Kunde kunde)
    {
        while (true)
        {
            SeKonti(kunde);
            Console.WriteLine("Vælg konto");
            string kontoNummer = Console.ReadLine();
            try
            {
                return service.SelectKonto(kunde, kontoNummer);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    static void Hæv(BankKonto konto)
    {
        Console.WriteLine("Indtast det beløb, du vil hæve:");
        service.Withdraw(konto, Convert.ToDouble(Console.ReadLine()));
    }
    static void Indbetal(BankKonto konto)
    {
        Console.WriteLine("Indtast det beløb, du vil indbetale:");
        service.Deposit(konto, Convert.ToDouble(Console.ReadLine()));
    }
    static void Administrator()
    {
        while (true)
        {
            Console.WriteLine("Vælg:");
            Console.WriteLine("1. Opret Kunde");
            Console.WriteLine("2. Opret Konto");
            Console.WriteLine("3. Se Kunde Info");
            Console.WriteLine("4. Se alle Kunder");
            Console.WriteLine("5. Se alle Kunder + Konti");
            Console.WriteLine("6. Anvend årlige renter");
            Console.WriteLine("7. Log af");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    OpretKunde();
                    break;
                case "2":
                    OpretKonto(VælgKunde());
                    break;
                case "3":
                    service.VisInfo(VælgKunde());
                    break;
                case "4":
                    service.PrintKunder();
                    break;
                case "5":
                    service.PrintAll();
                    break;
                case "6":
                    service.AnvendÅrligeRenter();
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("Ugyldigt Input");
                    break;
            }
        }
    }
    static Kunde VælgKunde()
    {
        while (true)
        {
            service.PrintKunder();
            Console.WriteLine("Indtast kunde ID:");
            string kundeId = Console.ReadLine();
            try
            {
                return service.SelectKunde(kundeId);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            
            
        }
    }
    static void OpretKunde()
    {
        while (true)
        {
            Console.WriteLine("Indtast kunde-type (senior, fordel eller normal):");
            string type = Console.ReadLine();
            Console.WriteLine("Indtast kundens navn:");
            string navn = Console.ReadLine();
            try
            {
                service.OpretKunde(navn, type);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    static void OpretKonto(Kunde kunde)
    {
        while (true)
        {
            Console.WriteLine("Indtast konto-type (opsparing eller løn):");
            string type = Console.ReadLine();
            Console.WriteLine("Indtast start saldo:");
            double startSaldo = Convert.ToDouble(Console.ReadLine());
            try
            {
                service.OpretKonto(kunde, type, startSaldo);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
