namespace Autovermietung;

public class Elektrofahrzeug : Fahrzeug
{
    private int ladezustand;

    public int Ladezustand
    {
        get => ladezustand;
        private set => ladezustand = Math.Clamp(value, 0, 100);
    }

    public Elektrofahrzeug(string marke, string modell, string farbe, double tagesmietpreis)
        : base(marke, modell, farbe, tagesmietpreis)
    {
        Ladezustand = 100;
    }

    public void Aufladen()
    {
        Ladezustand = 100;
        Console.WriteLine($"{Marke} {Modell} wurde aufgeladen.");
    }

    public override void StatusAnzeigen()
    {
        Console.WriteLine($"Elektrofahrzeug: {Marke} {Modell}, Farbe: {Farbe}, km: {Kilometerstand}, Verfügbar: {Verfuegbar}, Ladezustand: {Ladezustand}%");
    }
}
