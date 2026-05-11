namespace Bankkonto_Opgave_2.Models;

public abstract class Kunde
{
    public string KundeId { get; protected set; }
    public string Navn { get; protected set; }
    public List<BankKonto> Konti { get; set; } = new();

    protected Kunde(string kundeId, string navn)
    {
        Navn = navn;
        KundeId = kundeId;
    }
    public virtual double GetRenteBonus()
    {
        return 0.0;
    }
}