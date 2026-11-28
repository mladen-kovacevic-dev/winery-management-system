using Domain.Enumeracije;

namespace Domain.Modeli
{
    public class StavkaFakture
    {
        public string NazivVina { get; set; } = "";
        public KategorijaVina Kategorija { get; set; }
        public double ZapreminaFlase { get; set; }

        public int Kolicina { get; set; }
        public double CenaPoKomadu { get; set; }

        public double Iznos
        {
            get { return Kolicina * CenaPoKomadu; }
        }

        public StavkaFakture() { }

        public StavkaFakture(string nazivVina, KategorijaVina kategorija, double zapreminaFlase, int kolicina, double cenaPoKomadu)
        {
            NazivVina = nazivVina;
            Kategorija = kategorija;
            ZapreminaFlase = zapreminaFlase;
            Kolicina = kolicina;
            CenaPoKomadu = cenaPoKomadu;
        }
    }
}
