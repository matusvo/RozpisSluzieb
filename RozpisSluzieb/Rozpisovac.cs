using System;
using System.Collections.Generic;
using System.Linq;

namespace RozpisSluzieb
{
    // Výsledok rozpisu: zoznam pridelených služieb a čísla o spravodlivosti.
    public class VysledokRozpisu
    {
        public List<Pridelenie> Pridelenia { get; } = new List<Pridelenie>();

        // Koľko bodov práce (súčet náročností) kto naozaj dostal.
        public Dictionary<Osoba, double> Body { get; } = new Dictionary<Osoba, double>();

        // Koľko bodov by mal mať, keby sa práca delila presne rovnako medzi tých, čo sú k dispozícii (nechýbajú).
        // Je v tom započítaný aj zostatok z minulého rozpisu (kto urobil navyše, má podiel menší).
        public Dictionary<Osoba, double> FerovyPodiel { get; } = new Dictionary<Osoba, double>();

        // Počet služieb, na ktoré nikto nezostal (všetci boli preč).
        public int Neobsadene => Pridelenia.Count(p => p.Osoba == null);
    }

    // Tu je "mozog" aplikácie – rozhoduje, kto ktorú službu dostane.
    public static class Rozpisovac
    {
        // Vytvorí rozpis na zadaný počet týždňov od zadaného dňa.
        //
        // Ako to funguje (vlastnými slovami):
        // Ideme deň po dni. Pre každú úlohu v ten deň vyberieme človeka, ktorý je k dispozícii
        // a ktorý je najviac "dlžný" – teda doteraz urobil najmenej práce v porovnaní
        // s tým, koľko by mal (férový podiel). Férový podiel rastie len v dňoch, keď je
        // človek k dispozícii, takže kto bol na dovolenke, nemusí to potom dobiehať.
        // Body z minulého rozpisu (Osoba.Zostatok) sa pripočítajú hneď na začiatku.
        //
        // Pri výbere platí poradie:
        //   1. kto má v ten deň menej služieb (aby jeden človek nerobil všetko naraz),
        //   2. kto je najviac dlžný (body mínus férový podiel); kto robil túto úlohu
        //      naposledy, dostane prirážku, aby tú istú vec nerobil stále dookola,
        //   3. kto robil túto konkrétnu úlohu menejkrát (aby sa úlohy striedali),
        //   4. podľa mena – aby z rovnakých údajov vyšiel vždy rovnaký rozpis.
        public static VysledokRozpisu Vytvor(List<Osoba> osoby, List<Uloha> ulohy, DateTime od, int tyzdne)
        {
            var vysledok = new VysledokRozpisu();
            foreach (Osoba o in osoby)
            {
                vysledok.Body[o] = 0;
                // Prenos z minulého rozpisu: kto má zostatok +3 (urobil navyše), má teraz o 3 body menej práce.
                vysledok.FerovyPodiel[o] = -o.Zostatok;
            }

            // Koľkokrát kto robil ktorú úlohu – kľúč je dvojica (osoba, úloha).
            var kolkokrat = new Dictionary<(Osoba, Uloha), int>();

            // Kto robil ktorú úlohu naposledy.
            var naposledy = new Dictionary<Uloha, Osoba>();

            // Prirážka v bodoch za to, že úlohu robil naposledy (ako keby mal o toľko viac práce).
            const double PrirazkaZaOpakovanie = 3;

            // Ťažšie úlohy rozdeľujeme ako prvé, aby sa dali čo najlepšie vyvážiť ľahšími.
            List<Uloha> zoradeneUlohy = ulohy.OrderByDescending(u => u.Narocnost).ThenBy(u => u.Nazov).ToList();

            int pocetDni = tyzdne * 7;
            for (int i = 0; i < pocetDni; i++)
            {
                DateTime den = od.Date.AddDays(i);
                int indexDna = Dni.Index(den);

                List<Uloha> dnesneUlohy = zoradeneUlohy.Where(u => u.Dni.Contains(indexDna)).ToList();
                if (dnesneUlohy.Count == 0) continue;

                List<Osoba> pritomni = osoby.Where(o => o.JePritomna(den)).ToList();

                // Dnešnú prácu (súčet náročností) rozdelíme rovným dielom medzi tých, čo sú k dispozícii (nechýbajú).
                if (pritomni.Count > 0)
                {
                    double dielNaOsobu = dnesneUlohy.Sum(u => u.Narocnost) / (double)pritomni.Count;
                    foreach (Osoba o in pritomni)
                    {
                        vysledok.FerovyPodiel[o] += dielNaOsobu;
                    }
                }

                // Koľko služieb má kto dnes – na začiatku dňa nikto žiadnu.
                var dnesMa = pritomni.ToDictionary(o => o, o => 0);

                foreach (Uloha uloha in dnesneUlohy)
                {
                    if (pritomni.Count == 0)
                    {
                        vysledok.Pridelenia.Add(new Pridelenie { Datum = den, Uloha = uloha, Osoba = null });
                        continue;
                    }

                    Osoba vybrana = pritomni
                        .OrderBy(o => dnesMa[o])
                        .ThenBy(o => vysledok.Body[o] - vysledok.FerovyPodiel[o]
                                     + (Hodnota(naposledy, uloha) == o ? PrirazkaZaOpakovanie : 0))
                        .ThenBy(o => Hodnota(kolkokrat, (o, uloha)))
                        .ThenBy(o => o.Meno)
                        .First();

                    vysledok.Pridelenia.Add(new Pridelenie { Datum = den, Uloha = uloha, Osoba = vybrana });
                    vysledok.Body[vybrana] += uloha.Narocnost;
                    dnesMa[vybrana]++;
                    naposledy[uloha] = vybrana;
                    kolkokrat[(vybrana, uloha)] = Hodnota(kolkokrat, (vybrana, uloha)) + 1;
                }
            }

            return vysledok;
        }

        // Vráti hodnotu zo slovníka, alebo predvolenú hodnotu (0 alebo null), ak tam kľúč nie je.
        private static TV Hodnota<TK, TV>(Dictionary<TK, TV> slovnik, TK kluc)
        {
            return slovnik.TryGetValue(kluc, out TV hodnota) ? hodnota : default(TV);
        }
    }
}
