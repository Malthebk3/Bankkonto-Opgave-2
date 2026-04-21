public class FordelsKunde : Kunde
{
    public double RenteBonus { get; protected set; } = 0.01;

    public FordelsKunde(string kundeId, string navn): base(kundeId, navn)
    {
        
    }
    public override double GetRenteBonus()
    {
        return RenteBonus;
    }
}