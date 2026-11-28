using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;

namespace Database.Repozitorijumi
{
    public class FaktureRepozitorijum : IFaktureRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public FaktureRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }
        public Faktura DodajFakturu(Faktura faktura)
        {
            try
            {
                bazaPodataka.Tabele.Fakture.Add(faktura);
                bazaPodataka.SacuvajPromene();
                return faktura;
            }
            catch
            {
                return new Faktura();
            }
        }
        public Faktura PronadjiFakturuPoId(Guid id)
        {
            try
            {
                foreach (var faktura in bazaPodataka.Tabele.Fakture)
                    if (faktura.Id == id)
                        return faktura;

                return new Faktura();
            }
            catch
            {
                return new Faktura();
            }
        }
        public IEnumerable<Faktura> SveFakture()
        {
            try
            {
                return bazaPodataka.Tabele.Fakture;
            }
            catch
            {
                return new List<Faktura>();
            }
        }
    }
}
