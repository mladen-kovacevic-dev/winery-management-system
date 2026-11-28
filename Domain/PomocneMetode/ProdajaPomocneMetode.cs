using Domain.Enumeracije;
using Domain.Modeli;
using System;

namespace Domain.PomocneMetode
{
    public static class ProdajaPomocneMetode
    {
        public static (bool, string) ValidirajUlaz(
            string nazivVina,
            string adresaProdaje,
            int brojFlasa,
            double zapreminaFlase,
            Guid vinskiPodrumId)
        {
            if (string.IsNullOrWhiteSpace(nazivVina))
                return (false, "Nevalidan unos: naziv vina je prazan.");

            if (string.IsNullOrWhiteSpace(adresaProdaje))
                return (false, "Nevalidan unos: adresa prodaje je prazna.");

            if (brojFlasa <= 0)
                return (false, "Nevalidan unos: broj flasa mora biti veci od 0.");

            if (zapreminaFlase <= 0)
                return (false, "Nevalidan unos: zapremina flase mora biti veca od 0.");

            if (vinskiPodrumId == Guid.Empty)
                return (false, "Nevalidan unos: vinski podrum nije izabran.");

            return (true, "");
        }

        public static string NapraviKljuc(string naziv, KategorijaVina kategorija, double zapremina, double cena)
        {
            string n = naziv == null ? "" : naziv;
            return n + "|" + kategorija + "|" + zapremina + "|" + cena;
        }
        public static Faktura KreirajFakturu(List<StavkaFakture> stavke, TipProdaje tipProdaje, NacinPlacanja nacinPlacanja, double ukupanIznos)
        {
            Faktura faktura = new Faktura();
            faktura.TipProdaje = tipProdaje;
            faktura.NacinPlacanja = nacinPlacanja;
            for (int i = 0; i < stavke.Count; i++)
                faktura.Stavke.Add(stavke[i]);
            faktura.UkupanIznos = ukupanIznos;
            return faktura;
        }
    }

}
