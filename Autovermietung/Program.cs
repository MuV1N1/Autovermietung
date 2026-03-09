namespace Autovermietung;

class Program
{
    static void Main(string[] args)
    {
        Fahrzeug fahrzeug1 = new Fahrzeug("Renault", "Clio", "Grau", "ROW-MK-77", 100);
        Fahrzeug fahrzeug2 = new Fahrzeug("Opel", "Zafira Life M", "Schwarz", "ROW-SJ-2307", 200);
        Fahrzeug fahrzeug3 = new Fahrzeug("Skoda", "Fabia", "Grau", "ROW-ts-2307", 300);
        
        fahrzeug1.Mieten(10);
        fahrzeug1.Fahren(500);
        fahrzeug1.Rueckgabe();
        
        Console.WriteLine(Fahrzeug.getFlottenGroesse());

    }
}
