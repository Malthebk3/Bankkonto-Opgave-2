namespace Bankkonto_Opgave_2.Models;

public class Opsparingskonto : BankKonto
{
    public Opsparingskonto(string kontonummer, double saldo, string type): base(kontonummer, saldo, type)
    {
        Rente = 0.02;
    }
    public override void Withdraw(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Beløbet skal være positivt");

        if (amount > Saldo)
            throw new ArgumentException("Utilstrækkelige midler");
        
        Saldo -= amount;
        AddTransaction(-amount, "Hævet");
    }
}