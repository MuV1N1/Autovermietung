namespace Autovermietung;

public class Kleinwagen : Fahrzeug
{
    private bool sparsamFahrenAktiv;

    public bool SparsamFahrenAktiv
    {
        get => sparsamFahrenAktiv;
        private set => sparsamFahrenAktiv = value;
    }

    public Kleinwagen(string marke, string modell, string farbe, double tagesmietpreis)
        : base(marke, modell, farbe, tagesmietpreis)
    {
        SparsamFahrenAktiv = false;
    }

    public void SparsamFahren(bool aktivieren)
    {
        SparsamFahrenAktiv = aktivieren;
        Console.WriteLine($"Sparsam fahren für {Marke} {Modell}: {(SparsamFahrenAktiv ? "aktiv" : "deaktiviert")}");
    }

    public override void StatusAnzeigen()
    {
        Console.WriteLine($"Kleinwagen: {Marke} {Modell}, Farbe: {Farbe}, km: {Kilometerstand}, Verfügbar: {Verfuegbar}, SparsamFahrenAktiv: {SparsamFahrenAktiv}");
    }
}
