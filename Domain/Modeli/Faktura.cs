using Domain.Enumeracije;
using System.Collections.Generic;

namespace Domain.Modeli
{
    public class Faktura
    {
        public Guid Id { get; set; } = Guid.NewGuid();


        public TipProdaje TipProdaje { get; set; }

        public NacinPlacanja NacinPlacanja { get; set; }

        public List<StavkaFakture> Stavke { get; set; } = new List<StavkaFakture>();

        public double UkupanIznos { get; set; }

        public Faktura() { }

        public Faktura(TipProdaje tipProdaje, NacinPlacanja nacinPlacanja, List<StavkaFakture> stavke, double ukupanIznos)
        {
            TipProdaje = tipProdaje;
            NacinPlacanja = nacinPlacanja;
            Stavke = stavke;
            UkupanIznos = ukupanIznos;
        }
    }
}
