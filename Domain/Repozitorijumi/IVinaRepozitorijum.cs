using Domain.Modeli;
using System;
using System.Collections.Generic;

namespace Domain.Repozitorijumi
{
    public interface IVinaRepozitorijum
    {
        public Vino DodajVino(Vino vino);
        public Vino PronadjiVinoPoId(Guid id);
        public IEnumerable<Vino> SvaVina();
    }
}
