Automat automat = new Automat();
Console.WriteLine(automat.CzyMoznaKupic());
Console.WriteLine(automat.Bilety);
Wynik wynik = automat.Kup();
Console.WriteLine(wynik.UdaloSie);
Console.WriteLine(wynik.Komunikat);
Console.WriteLine(automat.Kup().UdaloSie);
Console.WriteLine(automat.Bilety);

public class Wynik
{
    public bool UdaloSie { get; }
    public string Komunikat { get; }

    public Wynik(bool udaloSie, string komunikat)
    {
        UdaloSie = udaloSie;
        Komunikat = komunikat;
    }
}

public class Automat
{
    public int Bilety { get; private set; } = 1;

    public bool CzyMoznaKupic()
    {
        return Bilety > 0;
    }

    public Wynik Kup()
    {
        if (!CzyMoznaKupic())
        {
            return new Wynik(false, "Brak biletow.");
        }
        Bilety = Bilety - 1;
        return new Wynik(true, "Bilet wydany.");
    }
}
