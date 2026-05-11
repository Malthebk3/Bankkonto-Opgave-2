using Bankkonto_Opgave_2.Models;

namespace Bankkonto_Opgave_2.Services;
public class BankService
{
    private int KundeCounter = 10000;
    private int KontoCounter = 100000;
    public readonly List<Kunde> kunder = [];
    public Kunde OpretKunde(string navn, string type)
    {
        Kunde kunde = type.ToLower() switch
        {
            "senior" => new SeniorKunde(GenerateKundeId(), navn),
            "fordel" => new FordelsKunde(GenerateKundeId(), navn),
            "normal" => new NormalKunde(GenerateKundeId(), navn),
            _ => throw new ArgumentException("Ukendt kunde type"),
        };
        kunder.Add(kunde);
        return kunde;
    }
    public BankKonto OpretKonto(Kunde kunde, string type, double startSaldo)
    {
        BankKonto konto = type.ToLower() switch
        {
            "opsparing" => new Opsparingskonto(GenerateKontonummer(), startSaldo, type),
            "løn" => new Lønkonto(GenerateKontonummer(), startSaldo, type),
            _ => throw new ArgumentException("Ukendt konto type"),
        };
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
            konto -= amount;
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
            konto += amount;
            Console.WriteLine("Deposit successful");
            Console.WriteLine("Balance: " + konto.Saldo);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Deposit failed: " + ex.Message);
        }
    }
    //Method overload, deposit using kontoNummer instead of BankKonto object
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

