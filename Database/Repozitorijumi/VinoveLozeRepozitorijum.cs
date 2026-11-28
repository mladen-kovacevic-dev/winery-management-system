using Domain.BazaPodataka;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;

namespace Database.Repozitorijumi
{
    public class VinoveLozeRepozitorijum : IVinoveLozeRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public VinoveLozeRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }
        public VinovaLoza DodajVinovuLozu(VinovaLoza loza)
        {
            try
            {
                bazaPodataka.Tabele.VinoveLoze.Add(loza);
                bazaPodataka.SacuvajPromene();
                return loza;
            }
            catch
            {
                return new VinovaLoza();
            }
        }
        public VinovaLoza PronadjiVinovuLozuPoId(Guid id)
        {
            try
            {
                foreach (var loza in bazaPodataka.Tabele.VinoveLoze)
                    if (loza.Id == id)
                        return loza;

                return new VinovaLoza();
            }
            catch
            {
                return new VinovaLoza();
            }
        }
        public bool AzurirajNivoSecera(Guid lozaId, double noviNivoSecera)
        {
            try
            {
                foreach (VinovaLoza l in bazaPodataka.Tabele.VinoveLoze)
                {
                    if (l.Id == lozaId)
                    {
                        l.NivoSecera = noviNivoSecera;
                        bazaPodataka.SacuvajPromene();
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }
        public bool AzurirajFazuZrelosti(Guid lozaId, FazaZrelosti novaFaza)
        {
            try
            {
                foreach (VinovaLoza l in bazaPodataka.Tabele.VinoveLoze)
                {
                    if (l.Id == lozaId)
                    {
                        l.FazaZrelosti = novaFaza;
                        bazaPodataka.SacuvajPromene();
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }
        public IEnumerable<VinovaLoza> SveVinoveLoze()
        {
            try
            {
                return bazaPodataka.Tabele.VinoveLoze;
            }
            catch
            {
                return new List<VinovaLoza>();
            }
        }
    }
}
