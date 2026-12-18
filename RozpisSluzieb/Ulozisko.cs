using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace RozpisSluzieb
{
    // Ukladanie a načítanie údajov do súboru XML v priečinku používateľa (AppData).
    // XmlSerializer je priamo v .NET Frameworku, netreba nič doinštalovať.
    public static class Ulozisko
    {
        // Cesta napr. C:\Users\meno\AppData\Roaming\RozpisSluzieb\udaje.xml
        public static string Priecinok =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RozpisSluzieb");

        public static string Cesta => Path.Combine(Priecinok, "udaje.xml");

        // Prevodník medzi objektom Udaje a textom XML.
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(Udaje));

        // Načíta údaje. Pri prvom spustení súbor neexistuje, vtedy vráti prázdne údaje.
        // Ak je súbor poškodený, vyhodí výnimku a okno to oznámi používateľovi.
        public static Udaje Nacitaj()
        {
            if (!File.Exists(Cesta))
            {
                return new Udaje();
            }

            Udaje udaje;
            using (var subor = File.OpenRead(Cesta))
            {
                udaje = (Udaje)Serializer.Deserialize(subor) ?? new Udaje();
            }

            // Ak by v súbore niečo chýbalo, doplníme prázdne zoznamy, aby program nespadol.
            if (udaje.Osoby == null) udaje.Osoby = new List<Osoba>();
            if (udaje.Ulohy == null) udaje.Ulohy = new List<Uloha>();
            if (udaje.PouziteMena == null) udaje.PouziteMena = new List<string>();
            if (udaje.PouziteUlohy == null) udaje.PouziteUlohy = new List<Uloha>();
            if (udaje.Hotove == null) udaje.Hotove = new List<Hotovo>();
            foreach (Osoba o in udaje.Osoby)
            {
                if (o.Nepritomnosti == null) o.Nepritomnosti = new List<Nepritomnost>();
            }
            foreach (Uloha u in udaje.Ulohy)
            {
                if (u.Dni == null) u.Dni = new List<int>();
            }
            return udaje;
        }

        // Zapíše všetky údaje do súboru (starý obsah sa prepíše).
        public static void Uloz(Udaje udaje)
        {
            Directory.CreateDirectory(Priecinok);
            using (var subor = File.Create(Cesta))
            {
                Serializer.Serialize(subor, udaje);
            }
        }

        // Poškodený súbor premenuje, aby sme ho neprepísali a dal sa ešte zachrániť.
        public static string OdlozPoskodeny()
        {
            string zaloha = Path.Combine(Priecinok, $"udaje-poskodene-{DateTime.Now:yyyyMMdd-HHmmss}.xml");
            File.Move(Cesta, zaloha);
            return zaloha;
        }
    }
}
