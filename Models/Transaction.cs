namespace Bankkonto_Opgave_2.Models;
public record Transaction(double Amount, string Type, DateTime Timestamp, double BalanceAfter)
{
    public override string ToString() => 
        $"{Timestamp:dd/MM HH:mm} | {Type,-8} | {Amount,10} | Saldo: {BalanceAfter}";
}