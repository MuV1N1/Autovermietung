namespace Autovermietung;

public class Transporter : Fahrzeug
{
    private float maxLadung;
    private float beladung;

    public float MaxLadung
    {
        get => maxLadung;
        private set => maxLadung = value < 0 ? 0 : value;
    }

    public float Beladung
    {
        get => beladung;
        private set => beladung = Math.Clamp(value, 0, MaxLadung);
    }

    public Transporter(string marke, string modell, string farbe, double tagesmietpreis, float maxLadung)
        : base(marke, modell, farbe, tagesmietpreis)
    {
        MaxLadung = maxLadung;
        Beladung = 0;
    }

    public override void Waschen()
    {
        Console.WriteLine($"{Marke} {Modell} wurde mit Spezialwäsche gewaschen.");
    }

    public override void StatusAnzeigen()
    {
        Console.WriteLine($"Transporter: {Marke} {Modell}, Farbe: {Farbe}, km: {Kilometerstand}, Verfügbar: {Verfuegbar}, MaxLadung: {MaxLadung}, Beladung: {Beladung}");
    }
}
