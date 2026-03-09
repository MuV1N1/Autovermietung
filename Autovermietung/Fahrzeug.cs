namespace Autovermietung;

public class Fahrzeug
{
    private string marke;
    private string modell;
    private string farbe;
    private string kennzeichen;
    private double tagesmietpreis;

    private static int _fahrzeugZaehler;
    private static int maxMietdauer = 28;

    public string Marke
    {
        get => marke;
        set
        {
            if (value == "")
                Console.WriteLine("Bitte Marke eingeben!");
            else
                marke = value;
        }
    }

    public string Modell
    {
        get => modell;
        set
        {
            if (value == "")
                Console.WriteLine("Bitte Modell eingeben!");
            else
                modell = value;
        }
    }

    public string Farbe
    {
        get => farbe;
        set => farbe = value;
    }

    public string Kennzeichen
    {
        get => kennzeichen;
        set => kennzeichen = value;
    }

    public double Tagesmietpreis
    {
        get => tagesmietpreis;
        private set
        {
            if (value < 0)
                Console.WriteLine("Ein Mietpreis von unter 0€ geht nicht");
            else
                tagesmietpreis = value;
        }
    }

    public int Kilometerstand { get; private set; } = 0;

    public bool Verfuegbar { get; private set; } = true;

    public Fahrzeug(string marke, string modell, string farbe, string kennzeichen, double tagesmietpreis)
    {
        Marke = marke;
        Modell = modell;
        Farbe = farbe;
        Kennzeichen = kennzeichen;
        Tagesmietpreis = tagesmietpreis;
        _fahrzeugZaehler++;
    }

    public void Fahren(int km)
    {
        const string car = "O--";
        const int topY = 0;
        const int carY = 2;
        const int goalY = 4;

        int consoleWidth = Console.WindowWidth;
        int trackWidth = Math.Max(10, consoleWidth - 2);

        for (int step = 0; step < km; step++)
        {
            Console.Clear();

            Console.SetCursorPosition(0, topY);
            Console.WriteLine("|" + new string('=', Math.Max(0, trackWidth - 2)) + " START " +
                              new string('=', Math.Max(0, trackWidth - 8)) + "|");

            Console.SetCursorPosition(0, goalY);
            Console.WriteLine("|" + new string('=', Math.Max(0, trackWidth - 2)) + " ZIEL " +
                              new string('=', Math.Max(0, trackWidth - 7)) + "|");

            int maxX = Math.Max(0, consoleWidth - car.Length);
            int x = Math.Min(step, maxX);

            Console.SetCursorPosition(x, carY);
            Console.Write(car);

            Thread.Sleep(50);
        }

        Kilometerstand += km;
    }

    public void Mieten(int tage)
    {
        if (tage > maxMietdauer)
        {
            Console.WriteLine("Die Mietdauer darf maximal " + maxMietdauer + " Tage betragen!");
        }
        else
        {
            Verfuegbar = false;
        }
    }

    public void Rueckgabe()
    {
        Verfuegbar = true;
    }

    public static int getFlottenGroesse()
    {
        return _fahrzeugZaehler;
    }

    public double KmInMeilen(double km)
    {
        return km / 1.60934;
    }

    public double MeilenInKm(double meilen)
    {
        return meilen * 1.60934;
    }
}