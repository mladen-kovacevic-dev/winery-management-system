using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Domain.Enumeracije;
using Domain.Modeli;

namespace Presentation.PomocneMetode
{
    public static class ProdajaPomocne
    {
        public static List<StavkaPonude> FormirajPonudu(IEnumerable<Vino> vina)
        {
            Dictionary<string, StavkaPonude> mapa = new Dictionary<string, StavkaPonude>();
            if (vina == null)
                return new List<StavkaPonude>();
            foreach (Vino v in vina)
            {
                if (v == null)
                    continue;
                string naziv = v.Naziv ?? "";
                string key = naziv + "|" + v.Kategorija + "|" + v.Zapremina.ToString("0.##", CultureInfo.InvariantCulture);
                if (!mapa.ContainsKey(key))
                {
                    mapa[key] = new StavkaPonude
                    {
                        Naziv = naziv,
                        Kategorija = v.Kategorija,
                        Zapremina = v.Zapremina,
                        Cena = v.Cena,
                        NaStanju = 0
                    };
                }
                mapa[key].NaStanju++;
            }
            return mapa.Values.OrderBy(s => s.Naziv).ThenBy(s => s.Kategorija).ThenBy(s => s.Zapremina).ToList();
        }
        public static void PrikaziPonudu(List<StavkaPonude> ponuda)
        {
            if (ponuda == null)
                ponuda = new List<StavkaPonude>();
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("RB | Naziv                      | Kategorija        | Zapremina | Cena   | Na stanju");
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
            for (int i = 0; i < ponuda.Count; i++)
            {
                StavkaPonude s = ponuda[i];
                string rb = (i + 1).ToString().PadLeft(2);
                string naziv = Skrati(s.Naziv, 25).PadRight(25);
                string kat = Skrati(s.Kategorija.ToString(), 16).PadRight(16);
                string zap = s.Zapremina.ToString("0.##").PadLeft(8);
                string cena = s.Cena.ToString("0.##").PadLeft(6);
                string stanje = s.NaStanju.ToString().PadLeft(8);
                Console.WriteLine(rb + " | " + naziv + " | " + kat + " | " + zap + " | " + cena + " | " + stanje);
            }
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
            Console.WriteLine();
        }
        private static string Skrati(string s, int max)
        {
            if (string.IsNullOrEmpty(s))
                return "";
            if (s.Length <= max)
                return s;
            return s.Substring(0, max);
        }
        public static int ProcitajRb(int max)
        {
            while (true)
            {
                Console.Write("Izaberite RB (0 - nazad): ");
                string s = Console.ReadLine() ?? "";
                if (!ProcitajIntDozvoliNulu(s, out int rb))
                {
                    Console.WriteLine("Neispravan unos. Unesite broj.");
                    Console.WriteLine();
                    continue;
                }
                if (rb == 0)
                    return 0;
                if (rb < 1 || rb > max)
                {
                    Console.WriteLine("Neispravan RB. Opseg je 1.." + max + " (ili 0 za nazad).");
                    Console.WriteLine();
                    continue;
                }
                return rb;
            }
        }
        public static int ProcitajKolicinu(int naStanju)
        {
            while (true)
            {
                Console.Write("Unesite kolicinu: ");
                string s = Console.ReadLine() ?? "";

                if (!ProcitajPozitivanInt(s, out int kolicina))
                {
                    Console.WriteLine("Neispravan unos. Unesite pozitivan broj.");
                    Console.WriteLine();
                    continue;
                }
                if (naStanju > 0 && kolicina > naStanju)
                {
                    Console.WriteLine("Napomena: Na stanju je " + naStanju + ". Ne brinite sistem je pokrenuo porizvodnju da obezbedi ostatak.");
                    Console.WriteLine();
                }
                return kolicina;
            }
        }
        public static string ProcitajAdresu()
        {
            while (true)
            {
                Console.Write("Unesite adresu prodaje: ");
                string adresa = Console.ReadLine() ?? "";
                adresa = adresa.Trim();
                if (adresa.Length == 0)
                {
                    Console.WriteLine("Adresa ne sme biti prazna.");
                    Console.WriteLine();
                    continue;
                }
                return adresa;
            }
        }
        private static bool ProcitajPozitivanInt(string s, out int vrednost)
        {
            vrednost = 0;
            string t = (s ?? "").Trim();
            if (!int.TryParse(t, out vrednost))
                return false;
            return vrednost > 0;
        }
        private static bool ProcitajIntDozvoliNulu(string s, out int vrednost)
        {
            vrednost = 0;
            string t = (s ?? "").Trim();
            if (!int.TryParse(t, out vrednost))
                return false;
            return vrednost >= 0;
        }
        public static bool ProcitajDouble(string s, out double vrednost)
        {
            vrednost = 0;
            string t = (s ?? "").Trim().Replace(',', '.');
            return double.TryParse(t, NumberStyles.Any, CultureInfo.InvariantCulture, out vrednost);
        }
        public static TipProdaje IzaberiTipProdaje()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Tip prodaje:");
                Console.WriteLine("1. RestoranskaProdaja");
                Console.WriteLine("2. DiskontPica");
                Console.Write("Izbor: ");
                string s = Console.ReadLine() ?? "";
                if (s == "1")
                    return TipProdaje.RestoranskaProdaja;
                if (s == "2")
                    return TipProdaje.DiskontPica;
                Console.WriteLine("Neispravan izbor. Pokusajte ponovo.");
            }
        }
        public static NacinPlacanja IzaberiNacinPlacanja()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Nacin placanja:");
                Console.WriteLine("1. Gotovina");
                Console.WriteLine("2. Predracun");
                Console.WriteLine("3. GotovinskiRacun");
                Console.Write("Izbor: ");
                string s = Console.ReadLine() ?? "";
                if (s == "1")
                    return NacinPlacanja.Gotovina;
                if (s == "2")
                    return NacinPlacanja.Predracun;
                if (s == "3")
                    return NacinPlacanja.GotovinskiRacun;
                Console.WriteLine("Neispravan izbor. Pokusajte ponovo.");
            }
        }
        public class StavkaPonude
        {
            public string Naziv { get; set; } = "";
            public KategorijaVina Kategorija { get; set; }
            public double Zapremina { get; set; }
            public double Cena { get; set; }
            public int NaStanju { get; set; }
        }

    }
}
