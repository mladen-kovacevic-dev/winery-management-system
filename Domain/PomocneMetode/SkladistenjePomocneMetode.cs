using System;
using Domain.Modeli;

namespace Domain.PomocneMetode
{
    public static class SkladistenjePomocneMetode
    {
        public static bool PaletaValidna(Paleta p)
        {
            return p != null &&
                   p.Id != Guid.Empty &&
                   !string.IsNullOrWhiteSpace(p.Sifra);
        }

        public static int OgranicenjeBrojaPaleta(int brojPaleta, int maxPoIsporuci)
        {
            if (brojPaleta <= 0)
                return 0;

            if (brojPaleta > maxPoIsporuci)
                return maxPoIsporuci;

            return brojPaleta;
        }
    }
}
