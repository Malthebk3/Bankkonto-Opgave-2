namespace Bankkonto_Opgave_2.Models;

public abstract class BankKonto(string kontonummer, double saldo, string type)
{
    public double Saldo { get; protected set; } = saldo;
    public double Rente { get; protected set; }
    public string Kontonummer { get; protected set; } = kontonummer;
    public string Type { get; protected set; } = type;
    public IReadOnlyList<Transaction> TransactionHistory { get; private set; } = [];
    protected void AddTransaction(double amount, string type)
    {
        var transaction = new Transaction(amount, type, DateTime.Now, Saldo);
        var history = new List<Transaction>(TransactionHistory) { transaction };
        
        if (history.Count > 5) history.RemoveAt(0);
        
        TransactionHistory = history;
    }

    public abstract void Withdraw(double amount);
    public void Deposit(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Beløbet skal være positivt");

        Saldo += amount;
        AddTransaction(amount, "Indsat");
    }
    public void AnvendRenter(double renter)
    {
        Saldo += renter;
    }
    //Operator overload
    public static BankKonto operator +(BankKonto konto, double amount)
    {
        konto.Deposit(amount);
        return konto;
    }
    public static BankKonto operator -(BankKonto konto, double amount)
    {
        konto.Withdraw(amount);
        return konto;
    }
}

