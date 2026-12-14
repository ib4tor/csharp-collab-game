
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

    private string[] pokoje = { "Recepcja", "Magazyn", "Serwerownia", "Wyjscie" };
    DziennikWypraw dziennikWypraw = new DziennikWypraw();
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

    public void Start() {
        pokoj = 1;
        energia = EnergiaPoczatkowa;
        karta = false;
        bezpiecznik = false;
        zasilanie = false;
        koniec = false;
        wygrana = false;
        dziennikWypraw.Reset();
    }

    private void ZakonczTure() {
        energia = energia - 1;
        if (wygrana) {
            koniec = true;
        } else if (energia <= 0) {
            koniec = true;
        }
    }

    public WynikOperacji Idz(string? kierunek) {
        if (!CzyMoznaIsc(kierunek)) {
            return new WynikOperacji(false, "Nie można wykonać tego ruchu.");
        }

        int nastepnyPokoj = kierunek == "prawo" ? pokoj + 1 : pokoj - 1;
        pokoj = nastepnyPokoj;
        dziennikWypraw.Odwiedz(pokoj);
        dziennikWypraw.DodajWpis($"Wykonano ruch w {kierunek}");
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
            return new WynikOperacji(true, $"Wykonano akcję z {co}");
        }
        return new WynikOperacji(false, $"Nie można wykonać akcji z {co}");
    }

    bool CzyMoznaWykonac(string? co) {
        if (koniec == false) {
            if (co == "karta") {
                if (pokoj == 1 && karta == false) {
                    dziennikWypraw.DodajWpis($"Zebrano przedmiot {co}");
                    return true;
                } else {
                    return false;
                }
            }

            if (co == "bezpiecznik") {
                if (pokoj == 2 && bezpiecznik == false && zasilanie == false) {
                    dziennikWypraw.DodajWpis($"Zebrano przedmiot {co}");
                    return true;
                } else {
                    return false;
                }
            }

            if (co == "napraw") {
                if (pokoj == 3 && bezpiecznik == true && zasilanie == false) {
                    dziennikWypraw.DodajWpis($"Naprawiono skrzynkę z bezpiecznikami");
                    return true;
                } else {
                    return false;
                }
            }
        } else {
            // Console.WriteLine("Brak energii.");
        }

        if (co == "wyjdz") {
            if (pokoj == 4 && karta && zasilanie) {
                wygrana = true;
                koniec = true;
                // movesCounter += 1;
                dziennikWypraw.DodajWpis($"Gracz wyszedł z serwerowni");
                return true;
                // ZakonczTure();
            } else if (pokoj != 4) {
                // Console.WriteLine("Tutaj nie ma wyjscia.");
                return false;
            } else if (pokoj == 4 && karta == false && zasilanie == false) {
                // Console.WriteLine("Nie posiadasz karty oraz zasilanie nie jest wlaczone.");
                return false;
            } else if (pokoj == 4 && karta == false) {
                // Console.WriteLine("Nie posiadasz karty.");
                return false;
            } else if (pokoj == 4 && zasilanie == false) {
                // Console.WriteLine("Zasilanie nie jest wlaczone.");
                return false;
            }
        }
        return false;
    }
}
