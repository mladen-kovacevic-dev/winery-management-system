using Domain.Modeli;
using System.Collections.Generic;

namespace Domain.BazaPodataka
{
    public class TabeleBazaPodataka
    {
        public List<Korisnik> Korisnici { get; set; } = new List<Korisnik>(); 

        public List<VinovaLoza> VinoveLoze { get; set; } = new List<VinovaLoza>();

        public List<Vino> Vina { get; set; } = new List<Vino>();

        public List<Paleta> Palete { get; set; } = new List<Paleta>();

        public List<VinskiPodrum> VinskiPodrumi { get; set; } = new List<VinskiPodrum>();

        public List<Faktura> Fakture { get; set; } = new List<Faktura>();

        public TabeleBazaPodataka() { }
    }
}
