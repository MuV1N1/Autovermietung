namespace Autovermietung;

class Program
{
    static void Main(string[] args)
    {
        PKW pkw = new PKW("Mercedes", "AMG", "Grau", 10000);
        Elektrofahrzeug elektrofahrzeug = new Elektrofahrzeug("Audi", "A3", "Blau", 12000);
        Kleinwagen kleinwagen = new Kleinwagen("BMW", "M3", "Grau", 15000);
        Transporter transporter = new Transporter("Volvo", "XC90", "Grau", 18000, 100);
        
        pkw.StatusAnzeigen();
        elektrofahrzeug.StatusAnzeigen();
        kleinwagen.StatusAnzeigen();
        transporter.StatusAnzeigen();
        
        Console.WriteLine(Fahrzeug.getFlottenGroesse());

    }
}
