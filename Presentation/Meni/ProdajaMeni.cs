using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Presentation.PomocneMetode;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Presentation.Meni
{
    public class ProdajaMeni
    {
        private readonly IProdajaServis prodajaServis;
        private readonly Guid vinskiPodrumId;

        public ProdajaMeni(IProdajaServis prodajaServis, Guid vinskiPodrumId)
        {
            this.prodajaServis = prodajaServis;
            this.vinskiPodrumId = vinskiPodrumId;
        }

        public void Prikazi()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("PRODAJA VINA");
                Console.WriteLine("------------");
                Console.WriteLine();

                List<Vino> svaVina;
                try
                {
                    svaVina = prodajaServis.PregledKataloga().ToList();
                }
                catch
                {
                    svaVina = new List<Vino>();
                }

                List<ProdajaPomocne.StavkaPonude> ponuda = ProdajaPomocne.FormirajPonudu(svaVina);

                if (ponuda.Count == 0)
                {
                    Console.WriteLine("Ponuda je prazna.");
                    Console.WriteLine("Pritisnite bilo koji taster za nazad...");
                    Console.ReadKey(true);
                    return;
                }

                ProdajaPomocne.PrikaziPonudu(ponuda);

                int rb = ProdajaPomocne.ProcitajRb(ponuda.Count);
                if (rb == 0)
                    return;

                ProdajaPomocne.StavkaPonude izabrano = ponuda[rb - 1];

                int kolicina = ProdajaPomocne.ProcitajKolicinu(izabrano.NaStanju);

                string adresa = ProdajaPomocne.ProcitajAdresu();

                var tip = ProdajaPomocne.IzaberiTipProdaje();
                var placanje = ProdajaPomocne.IzaberiNacinPlacanja();

                bool uspeh;
                string poruka;

                try
                {
                    (uspeh, poruka) = prodajaServis.ProdajVino(izabrano.Naziv, izabrano.Kategorija, kolicina, izabrano.Zapremina, adresa, vinskiPodrumId, tip, placanje);
                }
                catch
                {
                    uspeh = false;
                    poruka = "Greska tokom prodaje.";
                }

                Console.WriteLine();
                Console.WriteLine(poruka);
                Console.WriteLine();
                Console.WriteLine("Pritisnite bilo koji taster...");
                Console.ReadKey(true);
            }
        }
    }
}
