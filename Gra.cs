public class Gra {

    private DziennikWypraw _dziennik = new DziennikWypraw();

    public int OdczytLiczbyWpisow {
        get { return _dziennik.LiczbaWpisow; }
    }
    public int OdczytLiczbaOdwiedzonych {
        //nazwa "_dziennik" powinna byc dopasowana do pola dodanego przez osobe A, zrzekam sie odpowiedzialnosci do tego kodu.
        get { return _dziennik.LiczbaOdwiedzonych; }
    }

};