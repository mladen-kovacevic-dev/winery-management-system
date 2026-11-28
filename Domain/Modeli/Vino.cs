using Domain.Enumeracije;

namespace Domain.Modeli
{
    public class Vino
    {
        public Guid Id { get; set; } = Guid.NewGuid();


        public string Naziv { get; set; } = string.Empty;

        public KategorijaVina Kategorija { get; set; }

        public double Zapremina { get; set; }

        public string SifraSerije { get; set; } = string.Empty;

        public Guid VinovaLozaId { get; set; } = Guid.NewGuid();

        public DateTime DatumFlasiranja { get; set; }

        public double Cena { get; set; } = 0;


        public Vino() { }

        public Vino(string naziv, KategorijaVina kategorija, double zapremina, string sifraSerije, Guid vinovaLozaId, DateTime datumFlasiranja, double cena)
        {
            Naziv = naziv;
            Kategorija = kategorija;
            Zapremina = zapremina;
            SifraSerije = sifraSerije;
            VinovaLozaId = vinovaLozaId;
            DatumFlasiranja = datumFlasiranja;
            Cena = cena;
        }
    }
}
