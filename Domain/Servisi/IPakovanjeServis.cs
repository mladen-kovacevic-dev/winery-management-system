using Domain.Enumeracije;
using Domain.Modeli;
using System;

namespace Domain.Servisi
{
    public interface IPakovanjeServis
    {
        public (bool, Paleta) UpakujVinaUPaletu(string nazivVina, KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaOdredista, Guid vinskiPodrumId);

        public (bool, Paleta) PosaljiPrvuDostupnuUpakovanuPaletu(string nazivVina,  KategorijaVina kategorija, int brojFlasa, double zapreminaFlase, string adresaOdredista, Guid vinskiPodrumId);
    }
}
