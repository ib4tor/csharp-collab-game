public class Gra(){


    public WynikOperacji Akcja(string? co){
        if(CzyMoznaWykonac(co)){
            return new WynikOperacji(true, $"Wykonano akcję z {co}");
        }
        return new WynikOperacji(false, $"Nie można wykonać akcji z {co}");
    }

    bool CzyMoznaWykonac(string? co){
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
        } else {
            Console.WriteLine("Brak energii.");
        }

        if (co == "wyjdz") {
            if (pokoj == 4 && karta && zasilanie) {
                wygrana = true;
                koniec = true;
                movesCounter += 1;
                dziennikWypraw.DodajWpis($"Gracz wyszedł z serwerowni");
                ZakonczTure();
            } else if (pokoj != 4) {
                Console.WriteLine("Tutaj nie ma wyjscia.");
            } else if (pokoj == 4 && karta == false && zasilanie == false) {
                Console.WriteLine("Nie posiadasz karty oraz zasilanie nie jest wlaczone.");
            } else if (pokoj == 4 && karta == false) {
                Console.WriteLine("Nie posiadasz karty.");
            } else if (pokoj == 4 && zasilanie == false) {
                Console.WriteLine("Zasilanie nie jest wlaczone.");
            }
        }
    }
}