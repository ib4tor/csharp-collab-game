using System;
using System.Runtime.CompilerServices;
// WSPOLNY KONTRAKT. Wszystkie dane inicjalizujemy przed Start().
Gra gra = new Gra();

void Podsumowanie() {
    PokazOdkrycia();
    gra.Dziennik();
}

void PokazOdkrycia() {
    for (int i = 1; i <= 4; i++) {
        if (gra.CzyOdwiedzono(i)) {
            Console.WriteLine($"{i} {gra.Pokoje[i - 1]}");
        }
    }
    Console.WriteLine($"Odkryte: {gra.IloscOdkrytych()}");
    if (gra.IloscOdkrytych() == "2/4") {
        Console.WriteLine("Odkryto połowę mapy.");
    } else if (gra.IloscOdkrytych() == "4/4") {
        Console.WriteLine("Odkryto całą mapę.");
    }
}

void Dziennik() {
    Console.Write(gra.Dziennik());
}

Start();
while (true) {
    Console.Write("> ");
    string? wejscie = Console.ReadLine();
    if (wejscie == null) {
        Console.WriteLine("Koniec wejscia. Zamykam program.");
        break;
    }

    string polecenie = wejscie.Trim().ToLowerInvariant();
    if (polecenie == "koniec") {
        Console.WriteLine("Do zobaczenia!");
        break;
    }
    if (polecenie == "") {
        Console.WriteLine("Wpisz polecenie albo pomoc.");
        continue;
    }

    switch (polecenie) {
        case "start": {
                gra.Start();
                Start();
                break;
            }
        case "pomoc": Pomoc(); break;
        case "status": Status(); break;
        case "mapa": Mapa(); break;
        case "opis": Rozejrzyj(); break;
        case "lewo": gra.Idz("lewo"); break;
        case "prawo": {
                if (gra.CzyOdwiedzono(gra.Pokoj + 1) == false) {
                    if (gra.IloscOdkrytych() == "1/4") {
                        Console.WriteLine("To już Twój drugi odkryty pokój. Robisz postępy!");
                    } else if (gra.IloscOdkrytych() == "2/4") {
                        Console.WriteLine("Masz już 3 odkryte pokoje. Został ostatni!");
                    } else if (gra.IloscOdkrytych() == "3/4") {
                        Console.WriteLine("Gratulacje! Znasz już całą mapę.");
                    }
                }
                gra.Idz("prawo");

                break;
            }
        case "karta": gra.Akcja("karta"); break;
        case "bezpiecznik": gra.Akcja("bezpiecznik"); break;
        case "napraw": gra.Akcja("napraw"); break;
        case "wyjdz": {
                gra.Akcja("wyjdz");
                Wyjdz();
                break;
            }
        case "odkrycia": PokazOdkrycia(); break;
        case "dziennik": Dziennik(); break;
        case "podsumowanie": Podsumowanie(); break;
        case "mozliwe": Mozliwe(); break;
        default: Console.WriteLine("Nieznane polecenie. Wpisz pomoc."); break;
    }
}

void Wyjdz() {
    if (gra.Wygrana) {
        Console.WriteLine("GRATULACJE!!! Opuszczono serwerownie. Koniec gry.");
    } else {
        Console.WriteLine("Nie można jeszcze opuścić serwerowni.");
    }
}

void Mozliwe() {
    int licznik = 0;
    string tresc = "";
    if (gra.CzyMoznaIsc("prawo")) {
        if (licznik != 0) tresc += "\n";
        licznik++;
        tresc += " - prawo";
    }
    if (gra.CzyMoznaIsc("lewo")) {
        if (licznik != 0) tresc += "\n";
        licznik++;
        tresc += " - lewo";
    }
    if (gra.CzyMoznaWykonac("karta")) {
        if (licznik != 0) tresc += "\n";
        licznik++;
        tresc += " - karta";
    }
    if (gra.CzyMoznaWykonac("bezpiecznik")) {
        if (licznik != 0) tresc += "\n";
        licznik++;
        tresc += " - bezpiecznik";
    }
    if (gra.CzyMoznaWykonac("napraw")) {
        if (licznik != 0) tresc += "\n";
        licznik++;
        tresc += " - napraw";
    }
    if (gra.CzyMoznaWykonac("wyjdz")) {
        if (licznik != 0) tresc += "\n";
        licznik++;
        tresc += " - wyjdz";
    }
    if (licznik == 0) {
        Console.WriteLine("Brak dostępnych czynności.");
    } else {
        Console.WriteLine("Dostępne czynności:");
        Console.WriteLine(tresc);
    }
}

void Start() {
    Console.WriteLine("UCIECZKA Z SERWEROWNI: PIATEK, 16:59.");
    Console.WriteLine("Administrator napisal: u mnie dziala. Drzwi twierdza inaczej.");
    Console.WriteLine("Masz " + gra.Energia + " energii. Wpisz pomoc. Koniec zamyka program.");
    Rozejrzyj();
    Console.WriteLine("Odkryto nowy pokój!!! Witaj w " + gra.Pokoje[gra.Pokoj - 1]);
}

void Status() {
    Console.WriteLine("Pokoj: " + gra.Pokoj);
    Console.WriteLine("Odkryte pokoje: " + gra.IloscOdkrytych());
    Console.WriteLine("Ilosc krokow: " + gra.MovesCounter);
    Console.WriteLine("Energia: " + gra.EnergiaPasek());
    Console.WriteLine(gra.listaPostepu());
    Console.WriteLine(gra.progresPasek());
    Console.WriteLine("Energia: " + gra.EnergiaPasek() + " - " + gra.OcenaEnergii(gra.Energia));
    Console.WriteLine("Karta: " + gra.Karta);
    Console.WriteLine("Bezpiecznik: " + gra.Bezpiecznik);
    Console.WriteLine("Zasilanie: " + gra.Zasilanie);
    Console.WriteLine("Koniec: " + gra.Koniec);
    Console.WriteLine("Wygrana: " + gra.Wygrana);
}

string NazwaPokoju(int numer) {
    if (numer < 1 || numer > gra.Pokoje.Length) {
        return "Pokoj " + numer;
    }
    return gra.Pokoje[numer - 1];
}

void Pomoc() {
    Console.WriteLine("Z czym potrzebujesz pomocy?\n 1.RUCH \n 2.PRZEDMIOTY \n 3.INFORMACJE \n 4.STEROWANIE ROZGRYWKA");
    string? dPomoc = Console.ReadLine();
    if (dPomoc == "1") {
        Console.WriteLine("------ R U C H ------");
        Console.WriteLine("lewo  - ruch o jeden pokój w lewo (zabiera 1 energii)");
        Console.WriteLine("prawo  - ruch o jeden pokój w prawo (zabiera 1 energii)");
    } else if (dPomoc == "2") {
        Console.WriteLine("------ P R Z E D M I O T Y i D Z I A Ł A N I A ------");
        Console.WriteLine("karta        - próba zabrania karty (zabiera 1 energii)");
        Console.WriteLine("bezpiecznik  - próba zabrania bezpiecznika (zabiera 1 energii)");
        Console.WriteLine("napraw       - próba naprawy zasilania (zabiera 1 energii, mozna naprawic gdy ma sie bezpiecznik)");
        Console.WriteLine("wyjdz        - próba otwarcia drzwi (czynność w grze, nie wyjście z programu)");
    } else if (dPomoc == "3") {
        Console.WriteLine("------ I N F O R M A C J E ------");
        Console.WriteLine("pomoc        - polecenia i zasady");
        Console.WriteLine("status       - dane rozgrywki");
        Console.WriteLine("mapa         - cztery pokoje i jeden znacznik");
        Console.WriteLine("opis         - rozejrzenie się w aktualnym pokoju");
        Console.WriteLine("odkrycia     - odkryte pomieszczenia");
        Console.WriteLine("dziennik     - dziennik ostatnich udanych czynności");
        Console.WriteLine("podsumowanie - podsumowanie twojej rozgrywki");
        Console.WriteLine("mozliwe      - lista dostępnych czynności");
    } else if (dPomoc == "4") {
        Console.WriteLine("start        - nowa gra");
        Console.WriteLine("koniec       - zamknięcie programu (wyjście z gry)");
    } else {
        Console.WriteLine("Nieznane polecenie");
    }
}

void Mapa() {
    Console.WriteLine("-------- M A P A --------");
    for (int i = 1; i <= 4; i++) {
        string space = "";
        for (int s = 0; s <= i - 1; s++) { space += "  "; }
        string marker = "";
        if (gra.Pokoj == i) { marker = "<-- jesteś tutaj"; }
        string visitedMarker = "[ ]";
        if (gra.CzyOdwiedzono(i)) { visitedMarker = "[*]"; }
        Console.WriteLine(space + " " + visitedMarker + " " + NazwaPokoju(i) + " " + marker);
    }
    Console.WriteLine($"\n----- L E G E N D A -----\n[ ] - nieodkryty pokój\n[*] - odkryty pokój\n<-- - aktualna lokalizacja");
}

void Rozejrzyj() {
    int pokoj = gra.Pokoj;
    Console.WriteLine("Jestes w: " + NazwaPokoju(pokoj));
    if (pokoj == 1) {
        Console.WriteLine($"Następny pokój: {NazwaPokoju(pokoj + 1)}");
        Console.WriteLine($"Możliwy kierunek: prawo");
    } else if (pokoj < 4) {
        Console.WriteLine($"Poprzedni pokój: {NazwaPokoju(pokoj - 1)}");
        Console.WriteLine($"Następny pokój: {NazwaPokoju(pokoj + 1)}");
        Console.WriteLine($"Możliwe kierunki: prawo, lewo");

    } else if (pokoj == 4) {
        Console.WriteLine($"Poprzedni pokój: {NazwaPokoju(pokoj - 1)}");
        Console.WriteLine($"Możliwy kierunek: lewo");
    }
    if (gra.Energia == 0) {
        Console.WriteLine("Brak energi. Nałożono blokade ruchu.");
    }

    if (pokoj == 1) {
        Console.WriteLine("karta jest na biurku tylko przed zabraniem");
    } else if (pokoj == 2) {
        Console.WriteLine("bezpiecznik jest na półce tylko, gdy nie ma go w kieszeni i nie jest zamontowany");
    } else if (pokoj == 3) {
        if (gra.Zasilanie) Console.WriteLine("zasilanie włączone");
        if (!gra.Zasilanie) Console.WriteLine("zasilanie wyłączone");
    } else if (pokoj == 4) {
        Console.WriteLine("zbierz kartę i napraw zasilanie");
    }
}