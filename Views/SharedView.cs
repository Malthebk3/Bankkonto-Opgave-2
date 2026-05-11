using Bankkonto_Opgave_2.Models;
using Bankkonto_Opgave_2.Services;

namespace Bankkonto_Opgave_2.Views;
public class SharedView(BankService service)
{
    private readonly BankService _service = service;

    public void Transaktionshistorik(Kunde kunde)
    {
        foreach (BankKonto konto in kunde.Konti)
        {
            Console.WriteLine();
            Console.WriteLine($"   Konto: {konto.Kontonummer} ({konto.Type})");
            Console.WriteLine($"   Saldo: {konto.Saldo}");
            
            if (konto.TransactionHistory.Any())
            {
                Console.WriteLine("   Seneste transaktioner:");
                foreach (var tx in konto.TransactionHistory)
                {
                    Console.WriteLine($"   - {tx}");
                }
            }
            else
            {
                Console.WriteLine("   Ingen transaktioner endnu");
            }
        }
    }
}