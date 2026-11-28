using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;

namespace Database.Repozitorijumi
{
    public class VinaRepozitorijum : IVinaRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public VinaRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }
        public Vino DodajVino(Vino vino)
        {
            try
            {
                bazaPodataka.Tabele.Vina.Add(vino);
                bazaPodataka.SacuvajPromene();
                return vino;
            }
            catch
            {
                return new Vino();
            }
        }
        public Vino PronadjiVinoPoId(Guid id)
        {
            try
            {
                foreach (var vino in bazaPodataka.Tabele.Vina)
                    if (vino.Id == id)
                        return vino;

                return new Vino();
            }
            catch
            {
                return new Vino();
            }
        }
        public IEnumerable<Vino> SvaVina()
        {
            try
            {
                return bazaPodataka.Tabele.Vina;
            }
            catch
            {
                return new List<Vino>();
            }
        }
    }
}
