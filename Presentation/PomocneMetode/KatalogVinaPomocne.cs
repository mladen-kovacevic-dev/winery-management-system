using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Domain.Enumeracije;
using Domain.Modeli;

namespace Presentation.PomocneMetode
{
    public static class KatalogVinaPomocne
    {
        public static List<Vino> FiltrirajPoNazivu(List<Vino> vina, string deo)
        {
            if (string.IsNullOrWhiteSpace(deo))
                return new List<Vino>();
            string trazeno = deo.ToLower();
            return vina.Where(v => v != null && (v.Naziv ?? "").ToLower().Contains(trazeno)).ToList();
        }
        public static List<Vino> FiltrirajPoKategoriji(List<Vino> vina, KategorijaVina kategorija)
        {
            return vina.Where(v => v != null && v.Kategorija == kategorija).ToList();
        }
        public static List<Vino> FiltrirajPoZapremini(List<Vino> vina, double zapremina)
        {
            return vina.Where(v => v != null && Math.Abs(v.Zapremina - zapremina) < 0.0001).ToList();
        }
        public static Dictionary<string, (double Cena, int Kolicina)> FormirajPonudu(List<Vino> vina)
        {
            Dictionary<string, (double Cena, int Kolicina)> ponuda = new Dictionary<string, (double Cena, int Kolicina)>();
            for (int i = 0; i < vina.Count; i++)
            {
                Vino v = vina[i];
                if (v == null)
                    continue;
                string key = v.Naziv + "|" + v.Kategorija + "|" + v.Zapremina;
                if (!ponuda.ContainsKey(key))
                    ponuda[key] = (v.Cena, 0);
                ponuda[key] = (ponuda[key].Cena, ponuda[key].Kolicina + 1);
            }
            return ponuda;
        }
        public static Dictionary<string, (double Cena, int Kolicina)>
            FiltrirajPonuduPoNazivu(Dictionary<string, (double Cena, int Kolicina)> ponuda, string deo)
        {
            if (string.IsNullOrWhiteSpace(deo))
                return new Dictionary<string, (double Cena, int Kolicina)>();
            string trazeno = deo.ToLower();
            Dictionary<string, (double Cena, int Kolicina)> rezultat = new Dictionary<string, (double Cena, int Kolicina)>();
            foreach (var kv in ponuda)
                if (kv.Key.ToLower().Contains(trazeno))
                    rezultat[kv.Key] = kv.Value;
            return rezultat;
        }
        public static Dictionary<string, (double Cena, int Kolicina)> FiltrirajPonuduPoKategoriji(Dictionary<string, (double Cena, int Kolicina)> ponuda, KategorijaVina kategorija)
        {
            Dictionary<string, (double Cena, int Kolicina)> rezultat = new Dictionary<string, (double Cena, int Kolicina)>();
            foreach (var kv in ponuda)
                if (kv.Key.Contains("|" + kategorija + "|"))
                    rezultat[kv.Key] = kv.Value;
            return rezultat;
        }
        public static Dictionary<string, (double Cena, int Kolicina)> FiltrirajPonuduPoZapremini(Dictionary<string, (double Cena, int Kolicina)> ponuda, double zapremina)
        {
            Dictionary<string, (double Cena, int Kolicina)> rezultat = new Dictionary<string, (double Cena, int Kolicina)>();
            foreach (var kv in ponuda)
                if (kv.Key.EndsWith("|" + zapremina.ToString("0.##", CultureInfo.InvariantCulture)))
                    rezultat[kv.Key] = kv.Value;
            return rezultat;
        }
        public static bool ProcitajZapreminu(string unos, out double zapremina)
        {
            zapremina = 0;
            if (string.IsNullOrWhiteSpace(unos))
                return false;
            string s = unos.Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out zapremina);
        }
        public static void PrikaziTabelu(List<Vino> vina)
        {
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("RB  | Naziv                          | Kategorija       | Zapremina|  Cena  |  Sifra serije");
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
            for (int i = 0; i < vina.Count; i++)
            {
                Vino v = vina[i];
                if (v == null)
                    continue;
                string rb = (i + 1).ToString().PadRight(3);
                string naziv = (v.Naziv ?? "").PadRight(30);
                string kategorija = v.Kategorija.ToString().PadRight(16);
                string zapremina = v.Zapremina.ToString("0.##").PadRight(8);
                string cena = v.Cena.ToString("0.##").PadRight(6);
                string sifra = (v.SifraSerije ?? "");
                Console.WriteLine(rb + " | " + naziv + " | " + kategorija + " | " + zapremina + " | " + cena + " | " + sifra
                );
            }
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
        }
        public static void PrikaziTabeluPonude(Dictionary<string, (double Cena, int Kolicina)> ponuda)
        {
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("RB  | Naziv                          | Kategorija       | Zapremina|  Cena  | Kolicina");
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
            int rb = 1;
            foreach (var kv in ponuda)
            {
                string[] d = kv.Key.Split('|');
                string naziv = (d[0] ?? "").PadRight(30);
                string kategorija = d[1].PadRight(16);
                string zapremina = d[2].PadRight(8);
                string cena = kv.Value.Cena.ToString("0.##").PadRight(6);
                string kolicina = kv.Value.Kolicina.ToString().PadRight(8);
                Console.WriteLine(rb.ToString().PadRight(3) + " | " + naziv + " | " + kategorija + " | " + zapremina + " | " + cena + " | " + kolicina);
                rb++;
            }
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
        }
    }
}
