public class BankService
{
    private int KundeCounter = 10000;
    private int KontoCounter = 100000;
    private List<Kunde> kunder = new List<Kunde>();
    public Kunde OpretKunde(string navn, string type)
    {
        Kunde kunde;

        if (type == "senior")
        {
            kunde = new SeniorKunde(GenerateKundeId(), navn);
        }
        else if (type == "fordel")
        {
            kunde = new FordelsKunde(GenerateKundeId(), navn);
        }
        else if (type == "normal")
        {
            kunde = new NormalKunde(GenerateKundeId(), navn);
        }
        else
        {
            throw new ArgumentException("Ukendt kunde type");
        }

        kunder.Add(kunde);
        return kunde;
    }
    public BankKonto OpretKonto(Kunde kunde, string type, double startSaldo)
    {
        BankKonto konto;

        if (type == "opsparing")
        {
            konto = new Opsparingskonto(GenerateKontonummer(), startSaldo, type);
        }
        else if (type == "løn")
        {
            konto = new Lønkonto(GenerateKontonummer(), startSaldo, type);
        }
        else
        {
            throw new ArgumentException("Ukendt konto type");
        }
        kunde.Konti.Add(konto);
        return konto;
    }
    public Kunde SelectKunde(string kundeId)
    {
        foreach (Kunde kunde in kunder)
        {
            if(kunde.KundeId == kundeId)
            {
                return kunde;
            }
        }
        throw new ArgumentException($"Ingen kunde fundet med navnet: {kundeId}");
    }
    public BankKonto SelectKonto(Kunde kunde, string kontoNummer)
    {
        foreach (BankKonto konto in kunde.Konti)
        {
            if(konto.Kontonummer == kontoNummer)
            {
                return konto;
            }
        }
        throw new ArgumentException($"Ingen konto fundet med kontonummeret: {kontoNummer}");
    }
    public void Withdraw(BankKonto konto, double amount)
    {
        try
        {
            konto.Withdraw(amount);
            Console.WriteLine("Withdrawal successful");
            Console.WriteLine("Balance: " + konto.Saldo);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Withdrawal failed: " + ex.Message);
        }
    }
    public void Deposit(BankKonto konto, double amount)
    {
        try
        {
            konto.Deposit(amount);
            Console.WriteLine("Deposit successful");
            Console.WriteLine("Balance: " + konto.Saldo);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Deposit failed: " + ex.Message);
        }
    }
    //Method overload
    public void Deposit(Kunde kunde, string kontoNummer, double amount)
    {
        foreach(BankKonto konto in kunde.Konti)
        {
            if (konto.Kontonummer == kontoNummer)
            {
                konto.Deposit(amount);
                return;
            }
        }
        throw new ArgumentException("Konto ikke fundet");
    }
    public void PrintKunder()
    {
        foreach (Kunde kunde in kunder)
        {
            Console.WriteLine($"Kunde ID: {kunde.KundeId}, Navn: {kunde.Navn}");
        }
    }
    public void PrintAll()
    {
        foreach (Kunde kunde in kunder)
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
        Console.WriteLine($"Her er alt information om {kunde.Navn}:");
        Console.WriteLine($"Kunde ID: {kunde.KundeId}");
        Console.WriteLine($"Rente bonus: {kunde.GetRenteBonus()}");
        Console.WriteLine("Konti:");
        foreach (var konti in kunde.Konti)
        {
            Console.WriteLine($"Kontonummer: {konti.Kontonummer}, Konto-type: {konti.Type}, Saldo: {konti.Saldo}");
        }
    }
    public void AnvendÅrligeRenter()
    {
        foreach (Kunde kunde in kunder)
        {
            foreach (var konto in kunde.Konti)
            {
                double totalRente = konto.Rente + kunde.GetRenteBonus();

                double renter = konto.Saldo * totalRente;

                konto.AnvendRenter(renter);
            }
        }
    }
    private string GenerateKundeId()
    {
        KundeCounter++;
        return $"K-{KundeCounter}";
    }
    private string GenerateKontonummer()
    {
        KontoCounter++;
        return $"DK-{KontoCounter}";
    }
}