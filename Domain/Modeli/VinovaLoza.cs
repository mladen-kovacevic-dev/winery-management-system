using Domain.Enumeracije;

namespace Domain.Modeli
{
    public class VinovaLoza
    {
        public Guid Id { get; set; } = Guid.NewGuid();


        public string Naziv { get; set; } = string.Empty;

        public double NivoSecera { get; set; }

        public int GodinaSadnje { get; set; }

        public string RegionUzgoja { get; set; } = string.Empty;

        public FazaZrelosti FazaZrelosti { get; set; }

        public VinovaLoza() { }

        public VinovaLoza(string naziv, double nivoSecera, int godinaSadnje, string regionUzgoja, FazaZrelosti fazaZrelosti)
        {
            Naziv = naziv;
            NivoSecera = nivoSecera;
            GodinaSadnje = godinaSadnje;
            RegionUzgoja = regionUzgoja;
            FazaZrelosti = fazaZrelosti;
        }
    }
}
