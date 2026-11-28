using Domain.Konstante;
using Domain.Enumeracije;
using Domain.Modeli;
using System;

namespace Domain.PomocneMetode
{
    public static class ProizvodnjaVinaPomocneMetode
    {
        private const string PREFIX_SIFRA = "VN-2025-";

        public static int IzracunajPotrebanBrojLoza(int brojFlasa, double zapreminaFlase)
        {
            double ukupnoLitara = brojFlasa * zapreminaFlase;
            return (int)Math.Ceiling(ukupnoLitara / ProizvodnjaVinaKonstante.LitaraPoLozi);
        }
        public static bool DozvoljenaZapremina(double zapreminaFlase)
        {
            return zapreminaFlase == ProizvodnjaVinaKonstante.ZapreminaMalaFlasa ||
                   zapreminaFlase == ProizvodnjaVinaKonstante.ZapreminaVelikaFlasa;
        }
        public static bool ValidanZahtev(string nazivVina, int brojFlasa, double zapreminaFlase)
        {
            if (string.IsNullOrWhiteSpace(nazivVina))
                return false;

            if (brojFlasa <= 0)
                return false;

            if (!DozvoljenaZapremina(zapreminaFlase))
                return false;
            return true;
        }
        public static string FormirajSifruSerije(Guid vinoId)
        {
            return PREFIX_SIFRA + vinoId;
        }
        public static bool VinoJeSacuvano(Vino vino)
        {
            return vino != null && !string.IsNullOrWhiteSpace(vino.Naziv) && vino.Id != Guid.Empty;
        }
        public static Vino KreirajVino(string nazivVina, KategorijaVina kategorija, double zapreminaFlase, Guid vinovaLozaId)
        {
            Vino vino = new Vino();
            vino.Id = Guid.NewGuid();
            vino.Naziv = nazivVina;
            vino.Kategorija = kategorija;
            vino.Zapremina = zapreminaFlase;
            vino.VinovaLozaId = vinovaLozaId;
            vino.DatumFlasiranja = DateTime.Now;
            vino.Cena = IzracunajCenu(kategorija, zapreminaFlase);
            vino.SifraSerije = FormirajSifruSerije(vino.Id);
            return vino;
        }
        private static double BaznaCena(KategorijaVina kategorija)
        {
            if (kategorija == KategorijaVina.StolnoVino) return 450;
            if (kategorija == KategorijaVina.KvalitetnoVino) return 650;
            if (kategorija == KategorijaVina.PremiumVino) return 900;
            return 0;
        }
        public static double IzracunajCenu(KategorijaVina kategorija, double zapreminaFlase)
        {
            double baza = BaznaCena(kategorija);
            if (zapreminaFlase >= 1.5)
                return baza * 1.8;
            return baza;
        }
        public static bool JeValidnaLoza(VinovaLoza loza)
        {
            return loza != null && loza.Id != Guid.Empty && !string.IsNullOrWhiteSpace(loza.Naziv);
        }
        public static bool PotrebnoBalansiranje(VinovaLoza loza)
        {
            if (!JeValidnaLoza(loza))
                return false;

            return loza.NivoSecera > VinogradarstvoKonstante.OptimalniBrix;
        }
        public static int GodinaSadnjeTrenutna()
        {
            return DateTime.Now.Year;
        }
        public static string PodrazumevaniRegion()
        {
            return "Nepoznato";
        }
        public static VinovaLoza PraznaLoza()
        {
            VinovaLoza l = new VinovaLoza();
            l.Id = Guid.Empty;
            l.Naziv = "";
            return l;
        }
        public static bool JePraznaLoza(VinovaLoza loza)
        {
            return loza == null || loza.Id == Guid.Empty || string.IsNullOrWhiteSpace(loza.Naziv);
        }
        public static VinovaLoza IzaberiLozuZaFlasu(int i, int brojLoza, VinovaLoza[] loze)
        {
            if (loze == null || brojLoza <= 0)
                return PraznaLoza();
            int idx = i % brojLoza;
            return loze[idx];
        }
        public static double IzracunajCenu(KategorijaVina kategorija)
        {
            if (kategorija == KategorijaVina.KvalitetnoVino) return 650;
            if (kategorija == KategorijaVina.PremiumVino) return 900;
            if (kategorija == KategorijaVina.StolnoVino) return 450;
            return 0;
        }


    }
}
