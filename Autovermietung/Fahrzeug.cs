namespace Autovermietung;

public abstract class Fahrzeug
{
    private string marke;
    private string modell;
    private string farbe;

    private double tagesmietpreis;

    public int Kilometerstand { get; private set; }
    public bool Verfuegbar { get; private set; } = true;

    protected Fahrzeug(string marke, string modell, string farbe, double tagesmietpreis)
    {
        Marke = marke;
        Modell = modell;
        Farbe = farbe;
        Tagesmietpreis = tagesmietpreis;
    }

    public string Marke
    {
        get => marke;
        set => marke = string.IsNullOrWhiteSpace(value) ? "Unbekannt" : value;
    }

    public string Modell
    {
        get => modell;
        set => modell = string.IsNullOrWhiteSpace(value) ? "Unbekannt" : value;
    }

    public string Farbe
    {
        get => farbe;
        set => farbe = string.IsNullOrWhiteSpace(value) ? "Unbekannt" : value;
    }

    public double Tagesmietpreis
    {
        get => tagesmietpreis;
        private set => tagesmietpreis = value < 0 ? 0 : value;
    }

    public virtual void Fahren(int kilometer)
    {
        if (kilometer <= 0)
        {
            Console.WriteLine("Die Kilometeranzahl muss größer als 0 sein.");
            return;
        }

        Kilometerstand += kilometer;
        Console.WriteLine($"{Marke} {Modell} ist {kilometer} km gefahren.");
    }

    public virtual void Mieten(int tage)
    {
        if (tage <= 0)
        {
            Console.WriteLine("Die Mietdauer muss größer als 0 sein.");
            return;
        }

        Verfuegbar = false;
        Console.WriteLine($"{Marke} {Modell} wurde für {tage} Tage gemietet.");
    }

    public virtual void Rueckgabe()
    {
        Verfuegbar = true;
        Console.WriteLine($"{Marke} {Modell} wurde zurückgegeben.");
    }

    public virtual void Waschen()
    {
        Console.WriteLine($"{Marke} {Modell} wurde gewaschen.");
    }

    public abstract void StatusAnzeigen();

    public static int getFlottenGroesse()
    {
        return 0;
    }
}