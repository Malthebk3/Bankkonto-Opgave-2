public class Lønkonto : BankKonto
{
    public double Overtræk = 1000;
    public Lønkonto(string kontonummer, double saldo, string type): base(kontonummer, saldo, type)
    {
        Rente = 0.005;
    }
    public override void Withdraw(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Beløbet skal være positivt");

        if (amount > Saldo + Overtræk)
            throw new ArgumentException("Utilstrækkelige midler");
        
        Saldo -= amount;
    }
}