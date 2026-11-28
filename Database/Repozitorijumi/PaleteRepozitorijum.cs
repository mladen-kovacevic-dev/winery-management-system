using Domain.BazaPodataka;
using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;

namespace Database.Repozitorijumi
{
    public class PaleteRepozitorijum : IPaleteRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public PaleteRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public Paleta DodajPaletu(Paleta paleta)
        {
            try
            {
                bazaPodataka.Tabele.Palete.Add(paleta);
                bazaPodataka.SacuvajPromene();
                return paleta;
            }
            catch
            {
                return new Paleta();
            }
        }
        public Paleta PronadjiPaletuPoId(Guid id)
        {
            try
            {
                foreach (var paleta in bazaPodataka.Tabele.Palete)
                    if (paleta.Id == id)
                        return paleta;

                return new Paleta();
            }
            catch
            {
                return new Paleta();
            }
        }
        public bool AzurirajStatusPalete(Guid paletaId, StatusPalete noviStatus)
        {
            try
            {
                foreach (Paleta p in bazaPodataka.Tabele.Palete)
                {
                    if (p.Id == paletaId)
                    {
                        p.Status = noviStatus;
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
        public bool PostojeVinaUPaletama(List<Guid> vinaIds)
        {
            try
            {
                foreach (Paleta p in bazaPodataka.Tabele.Palete)
                {
                    foreach (Guid vinoIdUPaleti in p.VinaIds)
                    {
                        foreach (Guid trazenoVinoId in vinaIds)
                        {
                            if (vinoIdUPaleti == trazenoVinoId)
                                return true;
                        }
                    }
                }

                return false;
            }
            catch
            {
                return true;
            }
        }
        public IEnumerable<Paleta> SvePalete()
        {
            try
            {
                return bazaPodataka.Tabele.Palete;
            }
            catch
            {
                return new List<Paleta>();
            }
        }
    }
}
