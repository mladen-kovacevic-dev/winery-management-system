using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using Presentation.PomocneMetode;

namespace Presentation.Meni
{
    public class KatalogVinaMeni
    {
        private readonly IProdajaServis prodajaServis;
        public KatalogVinaMeni(IProdajaServis prodajaServis)
        {
            this.prodajaServis = prodajaServis;
        }
        public void Prikazi()
        {
            while (true)
            {
                AutentifikacijaPomocna.PrikaziMWRNaslov();
                Console.WriteLine("KATALOG VINA");
                Console.WriteLine("-------------");
                Console.WriteLine();
                Console.WriteLine("1. Ponuda");
                Console.WriteLine("2. Vina na stanju");
                Console.WriteLine("0. Nazad");
                Console.WriteLine();
                Console.Write("Izaberite opciju: ");
                string izbor = (Console.ReadLine() ?? "").Trim();
                if (izbor == "0") return;
                if (izbor == "1") PrikaziPonudu();
                else if (izbor == "2") PrikaziVinaNaStanju();
                else AutentifikacijaPomocna.PrikaziNeispravanIzbor();
            }
        }
        private void PrikaziPonudu()
        {
            Dictionary<string, (double Cena, int Kolicina)> ponuda = new Dictionary<string, (double Cena, int Kolicina)>();
            Dictionary<string, (double Cena, int Kolicina)> prikaz = new Dictionary<string, (double Cena, int Kolicina)>();
            try
            {
                IEnumerable<Vino> tmp = prodajaServis.PregledKataloga();
                if (tmp == null)
                    tmp = new List<Vino>();
                List<Vino> svaVina = tmp.Where(v => v != null).ToList();
                ponuda = KatalogVinaPomocne.FormirajPonudu(svaVina);
                prikaz = new Dictionary<string, (double Cena, int Kolicina)>(ponuda);
            }
            catch
            {
                ponuda = new Dictionary<string, (double Cena, int Kolicina)>();
                prikaz = new Dictionary<string, (double Cena, int Kolicina)>();
            }
            while (true)
            {
                try
                {
                    AutentifikacijaPomocna.PrikaziMWRNaslov();
                    Console.WriteLine("PONUDA VINA");
                    Console.WriteLine("-----------");
                    Console.WriteLine();
                    if (prikaz.Count == 0) Console.WriteLine("Nema ponude.");
                    else KatalogVinaPomocne.PrikaziTabeluPonude(prikaz);
                    Console.WriteLine();
                    Console.WriteLine("1. Filtriraj po nazivu");
                    Console.WriteLine("2. Filtriraj po kategoriji");
                    Console.WriteLine("3. Filtriraj po zapremini");
                    Console.WriteLine("0. Nazad");
                    Console.WriteLine();
                    Console.Write("Izbor: ");
                    string izbor = (Console.ReadLine() ?? "").Trim();
                    if (izbor == "0")
                        return;
                    if (izbor == "1")
                    {
                        Console.Write("Unesite deo naziva: ");
                        string deo = (Console.ReadLine() ?? "").Trim();
                        prikaz = KatalogVinaPomocne.FiltrirajPonuduPoNazivu(prikaz, deo);
                    }
                    else if (izbor == "2")
                    {
                        KategorijaVina k = IzaberiKategoriju();
                        prikaz = KatalogVinaPomocne.FiltrirajPonuduPoKategoriji(prikaz, k);
                    }
                    else if (izbor == "3")
                    {
                        Console.Write("Unesite zapreminu: ");
                        string s = (Console.ReadLine() ?? "").Trim();
                        if (KatalogVinaPomocne.ProcitajZapreminu(s, out double z)) prikaz = KatalogVinaPomocne.FiltrirajPonuduPoZapremini(prikaz, z);
                        else AutentifikacijaPomocna.PrikaziNeispravanIzbor();
                    }
                    else
                    {
                        AutentifikacijaPomocna.PrikaziNeispravanIzbor();
                    }
                    Console.WriteLine();
                    Console.WriteLine("Pritisnite taster za nastavak...");
                    Console.ReadKey(true);
                }
                catch
                {
                    AutentifikacijaPomocna.PrikaziMWRNaslov();
                    Console.WriteLine("Greska pri prikazu ponude.");
                    Console.WriteLine();
                    Console.WriteLine("Pritisnite bilo koji taster...");
                    Console.ReadKey(true);
                }
            }
        }
        private void PrikaziVinaNaStanju()
        {
            while (true)
            {
                var vina = prodajaServis.PregledKataloga().ToList();
                AutentifikacijaPomocna.PrikaziMWRNaslov();
                Console.WriteLine("VINA NA STANJU");
                Console.WriteLine("--------------");
                Console.WriteLine();
                KatalogVinaPomocne.PrikaziTabelu(vina);
                Console.WriteLine();
                Console.WriteLine("1. Filtriraj po nazivu");
                Console.WriteLine("2. Filtriraj po kategoriji");
                Console.WriteLine("3. Filtriraj po zapremini");
                Console.WriteLine("0. Nazad");
                Console.WriteLine();
                Console.Write("Izbor: ");
                string izbor = (Console.ReadLine() ?? "").Trim();
                if (izbor == "0") return;
                if (izbor == "1")
                {
                    Console.Write("Unesite deo naziva: ");
                    vina = KatalogVinaPomocne.FiltrirajPoNazivu(vina, Console.ReadLine() ?? "");
                }
                else if (izbor == "2")
                {
                    KategorijaVina? k = IzaberiKategoriju();
                    if (k != null)
                        vina = KatalogVinaPomocne.FiltrirajPoKategoriji(vina, k.Value);
                }
                else if (izbor == "3")
                {
                    Console.Write("Unesite zapreminu: ");
                    if (KatalogVinaPomocne.ProcitajZapreminu(Console.ReadLine() ?? "", out double z))
                        vina = KatalogVinaPomocne.FiltrirajPoZapremini(vina, z);
                }
                Console.WriteLine();
                KatalogVinaPomocne.PrikaziTabelu(vina);
                Console.WriteLine("Pritisnite taster za nastavak...");
                Console.ReadKey(true);
            }
        }
        private KategorijaVina IzaberiKategoriju()
        {
            while (true)
            {
                Console.WriteLine("1. StolnoVino");
                Console.WriteLine("2. KvalitetnoVino");
                Console.WriteLine("3. PremiumVino");
                Console.WriteLine();
                Console.Write("Izbor: ");
                string i = (Console.ReadLine() ?? "").Trim();
                if (i == "1")
                    return KategorijaVina.StolnoVino;
                if (i == "2")
                    return KategorijaVina.KvalitetnoVino;
                if (i == "3")
                    return KategorijaVina.PremiumVino;
                AutentifikacijaPomocna.PrikaziNeispravanIzbor();
            }
        }

    }
}
