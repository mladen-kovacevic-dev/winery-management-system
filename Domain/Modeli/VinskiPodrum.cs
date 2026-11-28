namespace Domain.Modeli
{
    public class VinskiPodrum
    {
        public Guid Id { get; set; } = Guid.NewGuid();


        public string Naziv { get; set; } = string.Empty;

        public double TemperaturaSkladistenja { get; set; }
        
        public int MaksimalanBrojPaleta { get; set; }

        public VinskiPodrum() { }

        public VinskiPodrum(string naziv, double temperaturaSkladistenja, int maksimalanBrojPaleta)
        {
            Naziv = naziv;
            TemperaturaSkladistenja = temperaturaSkladistenja;
            MaksimalanBrojPaleta = maksimalanBrojPaleta;
        }
    }
}
