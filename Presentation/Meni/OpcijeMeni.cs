using System;
using System.Collections.Generic;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Presentation.PomocneMetode;

namespace Presentation.Meni
{
    public class OpcijeMeni
    {
        private readonly Korisnik prijavljen;
        private readonly IProdajaServis prodajaServis;
        private readonly IVinskiPodrumiRepozitorijum vinskiPodrumiRepo;

        public OpcijeMeni(
            Korisnik prijavljen,
            IProdajaServis prodajaServis,
            IVinskiPodrumiRepozitorijum vinskiPodrumiRepo)
        {
            this.prijavljen = prijavljen;
            this.prodajaServis = prodajaServis;
            this.vinskiPodrumiRepo = vinskiPodrumiRepo;
        }

        public void PrikaziMeni()
        {
            bool kraj = false;

            while (!kraj)
            {
                try
                {
                    AutentifikacijaPomocna.PrikaziMWRNaslov();
                    if (prijavljen == null)
                    {
                        Console.WriteLine("Korisnik nije prijavljen.");
                        Console.WriteLine();
                        Console.WriteLine("Pritisnite bilo koji taster...");
                        Console.ReadKey(true);
                        return;
                    }

                    Console.WriteLine("Prijavljeni korisnik: " + prijavljen.KorisnickoIme + " -> " + prijavljen.Uloga);
                    Console.WriteLine("--------------------------------------------");
                    Console.WriteLine("GLAVNI MENI");
                    Console.WriteLine("--------------------------------------------");
                    Console.WriteLine("1. Katalog vina");
                    Console.WriteLine("2. Prodaja vina");
                    Console.WriteLine("3. Pregled faktura");
                    Console.WriteLine("0. Izlaz");
                    Console.WriteLine();
                    Console.Write("Izaberite opciju: ");

                    string izbor = (Console.ReadLine() ?? "").Trim();

                    if (izbor == "1")
                    {
                        KatalogVinaMeni katalog = new KatalogVinaMeni(prodajaServis);
                        katalog.Prikazi();
                        continue;
                    }
                    else if (izbor == "2")
                    {
                        Guid podrumId = PronadjiPodrazumevaniPodrumId();
                        if (podrumId == Guid.Empty)
                        {
                            Console.WriteLine();
                            Console.WriteLine("Nema dostupnog vinskog podruma. Seeduj vinski podrum ili dodaj u bazu.");
                            Console.WriteLine("Pritisnite bilo koji taster...");
                            Console.ReadKey(true);
                            continue;
                        }

                        ProdajaMeni prodajaMeni = new ProdajaMeni(prodajaServis, podrumId);
                        prodajaMeni.Prikazi();
                        continue;
                    }
                    else if (izbor == "3")
                    {
                        PregledFakturaMeni faktureMeni = new PregledFakturaMeni(prodajaServis, prijavljen);
                        faktureMeni.Prikazi();
                        continue;
                    }
                    else if (izbor == "0")
                    {
                        kraj = true;
                        continue;
                    }
                    else
                    {
                        AutentifikacijaPomocna.PrikaziNeispravanIzbor();
                    }
                }
                catch
                {
                    AutentifikacijaPomocna.PrikaziMWRNaslov();
                    Console.WriteLine("Greska u glavnom meniju.");
                    Console.WriteLine();
                    Console.WriteLine("Pritisnite bilo koji taster...");
                    Console.ReadKey(true);
                }
            }
        }
        private Guid PronadjiPodrazumevaniPodrumId()
        {
            try
            {
                IEnumerable<VinskiPodrum> podrumi = vinskiPodrumiRepo.SviVinskiPodrumi();
                if (podrumi == null)
                    return Guid.Empty;

                foreach (VinskiPodrum p in podrumi)
                {
                    if (p != null && p.Id != Guid.Empty)
                        return p.Id;
                }

                return Guid.Empty;
            }
            catch
            {
                return Guid.Empty;
            }
        }
    }
}
