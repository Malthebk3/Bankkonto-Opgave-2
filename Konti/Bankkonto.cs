public abstract class BankKonto
{
    public double Saldo { get; protected set; }
    public double Rente { get; protected set; }
    public string Kontonummer { get; protected set; }
    public string Type { get; protected set; }
 
    protected BankKonto(string kontonummer, double saldo, string type)
    {
        Kontonummer = kontonummer;
        Saldo = saldo;
        Type = type;
    }
    public abstract void Withdraw(double amount);
    public void Deposit(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Beløbet skal være positivt");

        Saldo += amount;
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

