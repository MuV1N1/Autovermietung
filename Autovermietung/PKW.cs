namespace Autovermietung;

public class PKW : Fahrzeug
{
    private int tankstand;

    public int Tankstand
    {
        get => tankstand;
        private set => tankstand = Math.Clamp(value, 0, 100);
    }

    public PKW(string marke, string modell, string farbe, double tagesmietpreis)
        : base(marke, modell, farbe, tagesmietpreis)
    {
        Tankstand = 100;
    }

    public void Auftanken()
    {
        Tankstand = 100;
        Console.WriteLine($"{Marke} {Modell} wurde aufgetankt.");
    }

    public override void StatusAnzeigen()
    {
        Console.WriteLine($"PKW: {Marke} {Modell}, Farbe: {Farbe}, km: {Kilometerstand}, Verfügbar: {Verfuegbar}, Tankstand: {Tankstand}%");
    }
}