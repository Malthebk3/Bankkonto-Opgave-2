namespace Bankkonto_Opgave_2.Models;

public class SeniorKunde : Kunde
{
    public double RenteBonus { get; protected set; } = 0.02;

    public SeniorKunde(string kundeId, string navn): base(kundeId, navn)
    {
        
    }
    public override double GetRenteBonus()
    {
        return RenteBonus;
    }
}