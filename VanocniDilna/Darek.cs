namespace VanocniDilna;

public class Darek
{
    public string Nazev { get; set; }
    public double Cena { get; set; }

    public Darek(string nazev, double cena)
    {
        Nazev = nazev;
        Cena = cena;
    }
}