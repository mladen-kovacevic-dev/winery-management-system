using Domain.Modeli;
using System.Collections.Generic;

namespace Domain.Servisi
{
    public interface IVinogradarstvoServis
    {
        public VinovaLoza PosadiNovuLozu(string naziv, int godinaSadnje, string regionUzgoja);

        public VinovaLoza PromeniNivoSeceraZaProcenat(VinovaLoza loza, double procenat);

        IEnumerable<VinovaLoza> OberiLozeJedneSorte(string naziv, int brojLoza);

        public VinovaLoza PosadiLozuZaBalansiranje(string naziv, int godinaSadnje, string regionUzgoja, double nivoSeceraObraneLoze);

    }
}
