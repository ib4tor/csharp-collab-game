public class Gra {

    private string[] pokoje = ["Recepcja", "Magazyn", "Serwerownia", "Wyjscie"];
    private DziennikWypraw _dziennik = new DziennikWypraw();

    public int LiczbaWpisow {
        get { return _dziennik.LiczbaWpisow; }
    }
    public int LiczbaOdwiedzonych {
        //nazwa "_dziennik" powinna byc dopasowana do pola dodanego przez osobe A, zrzekam sie odpowiedzialnosci do tego kodu.
        get { return _dziennik.LiczbaOdwiedzonych; }
    }
    public bool CzyOdwiedzono(int numer) {
        return _dziennik.CzyOdwiedzono(numer);
    }
    public string PobierzWpis(int indeks) {
        return _dziennik.PobierzWpis(indeks);
    }
    public string NazwaPokoju(int numer) {

        if (numer >= 1 && numer <= 4) {
            return pokoje[numer - 1];
        }
        return "Nieznany pokój";
    }
};