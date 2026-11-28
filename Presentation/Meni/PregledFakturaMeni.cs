using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Servisi;
using Presentation.PomocneMetode;
using Domain.Repozitorijumi;


namespace Presentation.Meni
{
    public class PregledFakturaMeni
    {
        private readonly Korisnik prijavljen;
        private readonly IProdajaServis prodajaServis;
        public PregledFakturaMeni(IProdajaServis prodajaServis, Korisnik prijavljen)
        {
            this.prodajaServis = prodajaServis;
            this.prijavljen = prijavljen;
        }
        public void Prikazi()
        {
            try
            {
                if (prijavljen.Uloga != TipKorisnika.GlavniEnolog)
                {
                    AutentifikacijaPomocna.PrikaziMWRNaslov();
                    Console.WriteLine("PREGLED FAKTURA");
                    Console.WriteLine("--------------");
                    Console.WriteLine();
                    Console.WriteLine("Pristup zabranjen. Samo Glavni Enolog ima pravo pregleda faktura.");
                    Console.WriteLine();
                    Console.WriteLine("Pritisnite bilo koji taster...");
                    Console.ReadKey(true);
                    return;
                }
                while (true)
                {
                    AutentifikacijaPomocna.PrikaziMWRNaslov();
                    Console.WriteLine("PREGLED FAKTURA");
                    Console.WriteLine("--------------");
                    Console.WriteLine();
                    List<Faktura> fakture = new List<Faktura>();
                    try
                    {
                        fakture = prodajaServis.PregledSvihFaktura().ToList();
                    }
                    catch
                    {
                        fakture = new List<Faktura>();
                    }
                    if (fakture.Count == 0)
                    {
                        Console.WriteLine("Nema faktura.");
                        Console.WriteLine();
                        Console.WriteLine("0. Nazad");
                        Console.Write("Izaberite opciju: ");
                        string x = (Console.ReadLine() ?? "").Trim();
                        if (x == "0")
                            return;
                        continue;
                    }
                    PregledFakturaPomocne.PrikaziTabeluFaktura(fakture);
                    Console.WriteLine();
                    Console.WriteLine("Opcije:");
                    Console.WriteLine("1. Prikazi fakturu (unos RB)");
                    Console.WriteLine("2. Osvezi prikaz");
                    Console.WriteLine("0. Nazad");
                    Console.Write("Izaberite opciju: ");
                    string izbor = (Console.ReadLine() ?? "").Trim();
                    if (izbor == "0")
                        return;
                    if (izbor == "2")
                        continue;
                    if (izbor == "1")
                    {
                        Console.Write("Unesite RB fakture: ");
                        string s = Console.ReadLine() ?? "";
                        if (!PregledFakturaPomocne.ProcitajPozitivanInt(s, out int rb))
                            continue;
                        if (rb < 1 || rb > fakture.Count)
                            continue;
                        Faktura izabrana = fakture[rb - 1];
                        AutentifikacijaPomocna.PrikaziMWRNaslov();
                        Console.WriteLine("PREGLED FAKTURE");
                        Console.WriteLine("--------------");
                        Console.WriteLine();
                        PregledFakturaPomocne.PrikaziDetaljeFakture(izabrana);
                        Console.WriteLine();
                        Console.WriteLine("Pritisnite bilo koji taster...");
                        Console.ReadKey(true);
                        continue;
                    }
                    AutentifikacijaPomocna.PrikaziNeispravanIzbor();
                }
            }
            catch
            {
                AutentifikacijaPomocna.PrikaziMWRNaslov();
                Console.WriteLine("Greska pri prikazu faktura.");
                Console.WriteLine();
                Console.WriteLine("Pritisnite bilo koji taster...");
                Console.ReadKey(true);
            }
        }
    }

}
