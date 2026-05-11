using Bankkonto_Opgave_2.Services;
using Bankkonto_Opgave_2.Views;
using Bankkonto_Opgave_2.Models;

namespace Bankkonto_Opgave_2;

public class Program
{
    public static void Main()
    {
        BankService service = new();

        SeedData(service);

        MainMenuView.Start(service);
    }

    static void SeedData(BankService service)
    {
        Kunde kunde = service.OpretKunde("Jens Jensen", "normal");
        BankKonto løn1 = service.OpretKonto(kunde, "løn", 1000);
        BankKonto opsparing1 = service.OpretKonto(kunde, "opsparing", 10000);
        service.Deposit(opsparing1, 5000);
        service.Withdraw(løn1, 200);
        service.Withdraw(opsparing1, 2000);
        service.Deposit(løn1, 1000);
        service.Deposit(løn1, 500);

        Kunde kunde2 = service.OpretKunde("Hans Hansen", "normal");
        BankKonto løn2 = service.OpretKonto(kunde2, "løn", 5000);
        BankKonto opsparing2 = service.OpretKonto(kunde2, "opsparing", 50000);
        service.Deposit(opsparing2, 25000);
        service.Withdraw(løn2, 1000);
        service.Withdraw(opsparing2, 5000);
        service.Deposit(løn2, 2000);
        service.Deposit(løn2, 1000);
    }
}