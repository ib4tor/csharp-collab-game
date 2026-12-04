Paczkarnia a = new Paczkarnia();
Paczkarnia b = new Paczkarnia();
a.Przyjmij();
Console.WriteLine(a.LiczbaPaczek);
Console.WriteLine(b.LiczbaPaczek);
a.Reset();
Console.WriteLine(a.LiczbaPaczek);

public class Licznik
{
    public int Wartosc { get; private set; }
    public void Zwieksz() { Wartosc = Wartosc + 1; }
    public void Reset() { Wartosc = 0; }
}

public class Paczkarnia
{
    private Licznik _licznik = new Licznik();
    public int LiczbaPaczek
    {
        get { return _licznik.Wartosc; }
    }
    public void Przyjmij() { _licznik.Zwieksz(); }
    public void Reset() { _licznik.Reset(); }
}
