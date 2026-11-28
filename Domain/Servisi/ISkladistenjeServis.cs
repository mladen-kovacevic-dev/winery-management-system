using Domain.Modeli;
using System.Collections.Generic;

namespace Domain.Servisi
{
    public interface ISkladistenjeServis
    {
        public bool PrihvatiOtpremljenuPaletu(Paleta paleta);

        public IEnumerable<Paleta> IsporuciPaleteZaProdaju(int brojPaleta);
    }
}
