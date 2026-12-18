using System;
using System.Collections.Generic;
using System.Linq;

namespace RozpisSluzieb
{
    // Obdobie, keď osoba chýba (dovolenka, choroba, služobná cesta, tábor...). V tieto dni nedostane žiadnu službu.
    public class Nepritomnost
    {
        public DateTime Od { get; set; }
        public DateTime Do { get; set; }

        // Platí pre daný deň? (porovnávame len dátumy, bez času)
        public bool Obsahuje(DateTime den)
        {
            return den.Date >= Od.Date && den.Date <= Do.Date;
        }

        // Text do zoznamu, napr. "21. 12. – 27. 12. 2026 (7 dní)".
        public override string ToString()
        {
            int dni = (Do.Date - Od.Date).Days + 1;
            return Od.Date == Do.Date
                ? $"{Od:d. M. yyyy} (1 deň)"
                : $"{Od:d. M.} – {Do:d. M. yyyy} ({dni} dní)";
        }
    }

    // Jeden človek, ktorý robí služby.
    public class Osoba
    {
        public string Meno { get; set; } = "";

        // Farba ako číslo (ARGB), lebo farbu (Color) nevie XmlSerializer uložiť priamo.
        public int Farba { get; set; }

        public List<Nepritomnost> Nepritomnosti { get; set; } = new List<Nepritomnost>();

        // Body prenesené z minulého rozpisu: kladné = urobil navyše (dostane menej),
        // záporné = urobil menej alebo nespravil, čo mal (dostane viac).
        public double Zostatok { get; set; }

        // Je osoba v daný deň k dispozícii (nechýba)?
        public bool JePritomna(DateTime den)
        {
            return !Nepritomnosti.Any(n => n.Obsahuje(den));
        }

        public override string ToString() => Meno;
    }

    // Jedna úloha (služba), napr. "Umývanie riadu", náročnosť 3, každý deň.
    public class Uloha
    {
        public string Nazov { get; set; } = "";

        // 1 = ľahká (napr. poliať kvety), 5 = ťažká (napr. upratať kúpeľňu).
        public int Narocnost { get; set; } = 2;

        // Dni v týždni, kedy sa úloha robí: 0 = pondelok ... 6 = nedeľa.
        public List<int> Dni { get; set; } = new List<int>();
    }

    // Jedna pridelená služba: kto, čo a kedy robí.
    public class Pridelenie
    {
        public DateTime Datum { get; set; }
        public Uloha Uloha { get; set; }
        public Osoba Osoba { get; set; }   // null = v ten deň nie je k dispozícii nikto
    }

    // Odfajknutá (hotová) práca v rozpise: ktorá práca a v ktorý deň.
    // Ukladáme názov práce, lebo rozpis sa po každej zmene vytvára nanovo.
    public class Hotovo
    {
        public DateTime Datum { get; set; }
        public string Uloha { get; set; } = "";
    }

    // Všetky údaje, ktoré sa ukladajú do súboru.
    public class Udaje
    {
        public List<Osoba> Osoby { get; set; } = new List<Osoba>();
        public List<Uloha> Ulohy { get; set; } = new List<Uloha>();

        // Pamäť: všetky mená a práce, ktoré už niekto napísal. Ostanú aj po odstránení zo zoznamu,
        // takže nabudúce ich netreba písať znova – stačí na ne ťuknúť.
        public List<string> PouziteMena { get; set; } = new List<string>();
        public List<Uloha> PouziteUlohy { get; set; } = new List<Uloha>();

        // Posledný vytvorený rozpis si pamätáme len cez začiatok a počet týždňov.
        // Algoritmus je vždy rovnaký, takže z rovnakých údajov vyjde rovnaký rozpis.
        public DateTime? RozpisOd { get; set; }
        public int RozpisTyzdne { get; set; } = 2;

        // Práce, ktoré niekto v rozpise odfajkol ako hotové.
        public List<Hotovo> Hotove { get; set; } = new List<Hotovo>();
    }

    // Pomocné veci pre dni v týždni.
    public static class Dni
    {
        public static readonly string[] Skratky = { "Po", "Ut", "St", "Št", "Pi", "So", "Ne" };
        public static readonly string[] Nazvy = { "pondelok", "utorok", "streda", "štvrtok", "piatok", "sobota", "nedeľa" };

        // V C# je nedeľa 0 a pondelok 1. My chceme pondelok 0 ... nedeľa 6, ako sme zvyknutí.
        public static int Index(DateTime datum)
        {
            return ((int)datum.DayOfWeek + 6) % 7;
        }
    }
}
