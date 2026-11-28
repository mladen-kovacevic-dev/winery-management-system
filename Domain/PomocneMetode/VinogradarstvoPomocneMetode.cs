using Domain.Konstante;
using Domain.Modeli;
using System;

namespace Domain.PomocneMetode
{
    public static class VinogradarstvoPomocneMetode
    {
        private static readonly Random random = new Random();

        public static double GenerisiNasumicanNivoSecera()
        {
            return VinogradarstvoKonstante.MinimalniBrix +  random.NextDouble() * (VinogradarstvoKonstante.MaksimalniBrix - VinogradarstvoKonstante.MinimalniBrix);
        }
        public static double IzracunajBalansiraniNivoSecera(double pocetniNivo, double nivoObraneLoze)
        {
            if (nivoObraneLoze <= VinogradarstvoKonstante.OptimalniBrix)
                return pocetniNivo;

            double visak = nivoObraneLoze - VinogradarstvoKonstante.OptimalniBrix;
            return pocetniNivo - visak;
        }
        public static double OgranicenjeBrix(double brix)
        {
            if (brix < VinogradarstvoKonstante.MinimalniBrix)
                return VinogradarstvoKonstante.MinimalniBrix;
            if (brix > VinogradarstvoKonstante.MaksimalniBrix)
                return VinogradarstvoKonstante.MaksimalniBrix;
            return brix;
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
        public static bool ValidanNaziv(string naziv)
        {
            return !string.IsNullOrWhiteSpace(naziv);
        }
        public static bool ValidanRegion(string region)
        {
            return !string.IsNullOrWhiteSpace(region);
        }
        public static bool ValidnaGodina(int godina)
        {
            return godina > 0;
        }
        public static bool ValidanBroj(int broj)
        {
            return broj > 0;
        }
        public static bool ValidanProcenat(double procenat)
        {
            return procenat >= -100.0;
        }
    }
}
