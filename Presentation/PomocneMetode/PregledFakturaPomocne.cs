using System;
using System.Collections.Generic;
using System.Globalization;
using Domain.Modeli;


namespace Presentation.PomocneMetode
{
    public static class PregledFakturaPomocne
    {
        public static bool ProcitajPozitivanInt(string s, out int vrednost)
        {
            vrednost = 0;
            string t = (s ?? "").Trim();
            if (!int.TryParse(t, out int x))
                return false;
            if (x <= 0)
                return false;
            vrednost = x;
            return true;
        }
        public static void PrikaziTabeluFaktura(List<Faktura> fakture)
        {
            Console.WriteLine("----------------------------------------------------------------------------------------------------");
            Console.WriteLine("| RB | TipProdaje           | NacinPlacanja        | Stavki | UkupanIznos |");
            Console.WriteLine("----------------------------------------------------------------------------------------------------");
            for (int i = 0; i < fakture.Count; i++)
            {
                Faktura f = fakture[i];
                if (f == null)
                    continue;
                string rb = (i + 1).ToString().PadLeft(2);
                string tip = Skrati((f.TipProdaje.ToString() ?? ""), 19).PadRight(19);
                string nacin = Skrati((f.NacinPlacanja.ToString() ?? ""), 20).PadRight(20);
                int stavki = 0;
                try
                {
                    if (f.Stavke != null)
                        stavki = f.Stavke.Count;
                }
                catch
                {
                    stavki = 0;
                }
                string stavkiS = stavki.ToString().PadLeft(6);
                double ukupan = 0;
                try
                {
                    ukupan = f.UkupanIznos;
                }
                catch
                {
                    ukupan = 0;
                }
                string iznos = ukupan.ToString("0.##", CultureInfo.InvariantCulture).PadLeft(11);
                Console.WriteLine("| " + rb + " | " + tip + " | " + nacin + " | " + stavkiS + " | " + iznos + " |");
            }
            Console.WriteLine("----------------------------------------------------------------------------------------------------");
        }
        public static void PrikaziDetaljeFakture(Faktura f)
        {
            if (f == null)
            {
                Console.WriteLine("Faktura nije validna.");
                return;
            }
            Console.WriteLine("==================================== FAKTURA ====================================");
            Console.WriteLine("ID fakture : " + f.Id);
            Console.WriteLine("Tip        : " + f.TipProdaje);
            Console.WriteLine("Placanje   : " + f.NacinPlacanja);
            Console.WriteLine("Ukupno     : " + f.UkupanIznos.ToString("0.##", CultureInfo.InvariantCulture));
            Console.WriteLine("=================================================================================");
            Console.WriteLine();
            Console.WriteLine("STAVKE:");
            Console.WriteLine("---------------------------------------------------------------------------------");
            if (f.Stavke == null || f.Stavke.Count == 0)
            {
                Console.WriteLine("(Nema stavki)");
                Console.WriteLine("---------------------------------------------------------------------------------");
                return;
            }
            for (int i = 0; i < f.Stavke.Count; i++)
            {
                StavkaFakture s = f.Stavke[i];
                if (s == null)
                    continue;
                Console.WriteLine((i + 1).ToString() + ". " + (s.NazivVina ?? ""));
                Console.WriteLine("   Kategorija : " + s.Kategorija);
                Console.WriteLine("   Zapremina  : " + s.ZapreminaFlase.ToString("0.##", CultureInfo.InvariantCulture) + " L");
                Console.WriteLine("   Kolicina   : " + s.Kolicina);
                Console.WriteLine("   Cena/kom   : " + s.CenaPoKomadu.ToString("0.##", CultureInfo.InvariantCulture));
                Console.WriteLine("   Iznos      : " + s.Iznos.ToString("0.##", CultureInfo.InvariantCulture));
                Console.WriteLine();
            }
            Console.WriteLine("---------------------------------------------------------------------------------");
        }
        private static string Skrati(string s, int max)
        {
            if (string.IsNullOrEmpty(s))
                return "";
            if (s.Length <= max)
                return s;
            return s.Substring(0, max);
        }
    }
}
