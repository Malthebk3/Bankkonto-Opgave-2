using Bankkonto_Opgave_2.Services;

namespace Bankkonto_Opgave_2.Views;
public static class MainMenuView
{
    public static void Start(BankService service)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("1. Kunde");
            Console.WriteLine("2. Administrator");
            Console.WriteLine("3. Luk program");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var kundeView = new KundeView(service);
                    kundeView.Start();
                    break;

                case "2":
                    var adminView = new AdminView(service);
                    adminView.Start();
                    break;

                case "3":
                    return;

                default:
                    Console.WriteLine("Ugyldigt input");
                    break;
            }
        }
    }
}