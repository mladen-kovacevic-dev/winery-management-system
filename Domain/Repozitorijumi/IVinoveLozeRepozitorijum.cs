using Domain.Enumeracije;
using Domain.Modeli;
using System.Collections.Generic;

namespace Domain.Repozitorijumi
{
    public interface IVinoveLozeRepozitorijum
    {
        public VinovaLoza DodajVinovuLozu(VinovaLoza loza);

        public VinovaLoza PronadjiVinovuLozuPoId(Guid id);

        public IEnumerable<VinovaLoza> SveVinoveLoze();

        public bool AzurirajNivoSecera(Guid lozaId, double noviNivoSecera);

        public bool AzurirajFazuZrelosti(Guid lozaId, FazaZrelosti novaFaza);



    }
}
