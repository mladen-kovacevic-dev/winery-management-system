using System;
using System.Collections.Generic;
using Domain.Enumeracije;
using Domain.Modeli;

namespace Domain.Servisi
{
    public interface IProdajaServis
    {
        public(bool, string) ProdajVino(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaProdaje, Guid vinskiPodrumId, TipProdaje tipProdaje, NacinPlacanja nacinPlacanja);

        public (bool, string, List<StavkaFakture>, double) PrikupiStavkeFakture( string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaProdaje, Guid vinskiPodrumId);


        IEnumerable<Vino> PregledKataloga();

        IEnumerable<Faktura> PregledSvihFaktura();
    }
}
 