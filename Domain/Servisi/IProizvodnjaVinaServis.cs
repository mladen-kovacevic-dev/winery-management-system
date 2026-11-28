using Domain.Enumeracije;
using Domain.Modeli;
using System;
using System.Collections.Generic;

namespace Domain.Servisi
{
    public interface IProizvodnjaVinaServis
    {
        public bool ZapocniFermentaciju(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase);

        IEnumerable<Vino> PreuzmiProizvedenaVina();

    }
}