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
    public Gra(int energiaPoczatkowa = 10) {
        if (energiaPoczatkowa < 1) energiaPoczatkowa = 10;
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

    void Start() {
        dziennikWypraw.Reset();
    }


}