
public class Gra {
    private const int MaksEnergia = 10;
    private int energiaPoczatkowa;
    private int pokoj;
    private int energia;
    private bool karta;
    private bool bezpiecznik;
    private bool zasilanie;
    private bool koniec;
    private bool wygrana;
    private int movesCounter;

    private string[] pokoje = { "Recepcja", "Magazyn", "Serwerownia", "Wyjscie" };
    private DziennikWypraw dziennikWypraw = new DziennikWypraw();
    WynikOperacji wynikOperacji = new WynikOperacji(false, "");
    public Gra(int energiaPoczatkowa = 10) {
        if (energiaPoczatkowa < 1) energiaPoczatkowa = 10;
        EnergiaPoczatkowa = energiaPoczatkowa;
        Start();
    }

    public int EnergiaPoczatkowa {
        get { return energiaPoczatkowa; }
        private set { energiaPoczatkowa = value; }
    }

    public int Pokoj {
        get { return pokoj; }
        private set { pokoj = value; }
    }

    public int Energia {
        get { return energia; }
        private set { energia = value; }
    }

    public bool Karta {
        get { return karta; }
        private set { karta = value; }
    }

    public bool Bezpiecznik {
        get { return bezpiecznik; }
        private set { bezpiecznik = value; }
    }

    public bool Zasilanie {
        get { return zasilanie; }
        private set { zasilanie = value; }
    }

    public bool Koniec {
        get { return koniec; }
        private set { koniec = value; }
    }

    public bool Wygrana {
        get { return wygrana; }
        private set { wygrana = value; }
    }

    public int MovesCounter {
        get { return movesCounter; }
        private set { movesCounter = value; }
    }

    public void Start() {
        pokoj = 1;
        energia = EnergiaPoczatkowa;
        karta = false;
        bezpiecznik = false;
        zasilanie = false;
        koniec = false;
        wygrana = false;
        movesCounter = 0;
        dziennikWypraw.Reset();
    }

    public bool CzyOdwiedzono(int numer) {
        return dziennikWypraw.CzyOdwiedzono(numer);
    }

    public string IloscOdkrytych() {
        return dziennikWypraw.IloscOdkrytych();
    }
    public string Dziennik() {
        string wpis = "";
        if (dziennikWypraw.LiczbaWpisow == 0) {
            return "Historia jest pusta. Brak wpisów.\n";
        } else {
            for (int i = 0; i < 3; i++) {
                if (dziennikWypraw.LiczbaWpisow >= i + 1) {
                    wpis += $"{i + 1}. {dziennikWypraw.PobierzWpis(i)}\n";
                }
            }
            return wpis;
        }
    }

    private void ZakonczTure() {
        energia = energia - 1;
        if (wygrana) {
            koniec = true;
        } else if (energia <= 0) {
            koniec = true;
        }
    }

    //     void Status() {
    //     Console.WriteLine("Pokoj: " + pokoj);
    //     Console.WriteLine("Odkryte pokoje: " + dziennikWypraw.IloscOdkrytych());
    //     Console.WriteLine("Ilosc krokow: " + movesCounter);
    //     Console.WriteLine("Energia: " + EnergiaPasek());
    //     Console.WriteLine(listaPostepu());
    //     Console.WriteLine(progresPasek());
    //     Console.WriteLine("Energia: " + EnergiaPasek() + " - " + OcenaEnergii(energia));
    //     Console.WriteLine("Karta: " + karta);
    //     Console.WriteLine("Bezpiecznik: " + bezpiecznik);
    //     Console.WriteLine("Zasilanie: " + zasilanie);
    //     Console.WriteLine("Koniec: " + koniec);
    //     Console.WriteLine("Wygrana: " + wygrana);
    // }

    public WynikOperacji Idz(string? kierunek) {
        if (!CzyMoznaIsc(kierunek)) {
            return new WynikOperacji(false, "Nie można wykonać tego ruchu.");
        }


        int nastepnyPokoj = kierunek == "prawo" ? pokoj + 1 : pokoj - 1;
        pokoj = nastepnyPokoj;
        if (dziennikWypraw.CzyOdwiedzono(pokoj) == false) {
            if (dziennikWypraw.IloscOdkrytych() == "1/4") {
                Console.WriteLine("To już Twój drugi odkryty pokój. Robisz postępy!");
            } else if (dziennikWypraw.IloscOdkrytych() == "2/4") {
                Console.WriteLine("Masz już 3 odkryte pokoje. Został ostatni!");
            } else if (dziennikWypraw.IloscOdkrytych() == "3/4") {
                Console.WriteLine("Gratulacje! Znasz już całą mapę.");
            }
        }
        dziennikWypraw.Odwiedz(pokoj);
        dziennikWypraw.DodajWpis($"Wykonano ruch w {kierunek}");
        movesCounter += 1;

        ZakonczTure();
        return new WynikOperacji(true, $"Wykonano ruch w {kierunek}.");
    }

    public bool CzyMoznaIsc(string? kierunek) {
        if (koniec || (kierunek != "prawo" && kierunek != "lewo")) {
            return false;
        }

        int nastepnyPokoj = kierunek == "prawo" ? pokoj + 1 : pokoj - 1;
        return nastepnyPokoj >= 1 && nastepnyPokoj <= 4;
    }

    public WynikOperacji Akcja(string? co) {
        if (CzyMoznaWykonac(co)) {
            dziennikWypraw.DodajWpis($"Wykonano akcję z {co}");
            if (co == "karta") {
                karta = true;
            } else if (co == "bezpiecznik") {
                bezpiecznik = true;
            } else if (co == "napraw") {
                zasilanie = true;
                bezpiecznik = false;
            } else if (co == "wyjdz") {
                wygrana = true;
            }
            ZakonczTure();
            return new WynikOperacji(true, $"Wykonano akcję z {co}");
        }
        return new WynikOperacji(false, $"Nie można wykonać akcji z {co}");
    }

    bool CzyMoznaWykonac(string? co) {
        if (koniec == false) {
            if (co == "karta") {
                if (pokoj == 1 && karta == false) {
                    return true;
                } else {
                    return false;
                }
            }

            if (co == "bezpiecznik") {
                if (pokoj == 2 && bezpiecznik == false && zasilanie == false) {
                    return true;
                } else {
                    return false;
                }
            }

            if (co == "napraw") {
                if (pokoj == 3 && bezpiecznik == true && zasilanie == false) {
                    return true;
                } else {
                    return false;
                }
            }
        }

        if (co == "wyjdz") {
            if (pokoj == 4 && karta && zasilanie) {
                return true;
            } else if (pokoj != 4) {
                return false;
            } else if (pokoj == 4 && karta == false && zasilanie == false) {
                return false;
            } else if (pokoj == 4 && karta == false) {
                return false;
            } else if (pokoj == 4 && zasilanie == false) {
                return false;
            }
        }
        return false;
    }

    public string progresPasek() {
        int count = 0;
        if (wygrana) {
            count++;
        }
        if (zasilanie) {
            count += 2;
        }
        if (bezpiecznik) {
            count++;
        }
        if (karta) {
            count++;
        }
        string bar = "progres: ";
        for (int i = 0; i < count; i++) {
            bar += "#";
        }

        return bar;
    }

    public string listaPostepu() {
        char marker = '*';
        char kartaMarker = karta ? marker : ' ';
        char bezpiecznikMarker = bezpiecznik ? marker : ' ';
        if (!bezpiecznik && zasilanie) bezpiecznikMarker = marker;
        char zasilanieMarker = zasilanie ? marker : ' ';
        char wygranaMarker = wygrana ? marker : ' ';

        return $"[{kartaMarker}] znaleziono kartę\n[{bezpiecznikMarker}] znaleziono bezpiecznik\n[{zasilanieMarker}] przywrócono zasilanie\n[{wygranaMarker}] Wygrana!";
    }

    public string EnergiaPasek() {
        string bar = "[";
        for (int i = 0; i < energia; i++) {
            bar += '#';
        }
        for (int i = 0; i < MaksEnergia - energia; i++) {
            bar += "_";
        }
        return bar + "]";
    }
    public string OcenaEnergii(int wartosc) {
        if (wartosc > MaksEnergia || wartosc < 0) return "Nieprawidłowa wartość";
        if (wartosc >= 7) {
            return "Duży zapas";
        } else if (wartosc >= 4) {
            return "Uważaj na zbędne ruchy";
        } else if (wartosc >= 1) {
            return "Niski zapas";
        } else {
            return "Brak energii";
        }
    }
}