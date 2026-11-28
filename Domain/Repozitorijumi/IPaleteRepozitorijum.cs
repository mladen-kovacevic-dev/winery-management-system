using Domain.Enumeracije;
using Domain.Modeli;
using System;
using System.Collections.Generic;

namespace Domain.Repozitorijumi
{
    public interface IPaleteRepozitorijum
    {
        public Paleta DodajPaletu(Paleta paleta);
        public Paleta PronadjiPaletuPoId(Guid id);
        public IEnumerable<Paleta> SvePalete();

        public bool AzurirajStatusPalete(Guid paletaId, StatusPalete noviStatus);

        public bool PostojeVinaUPaletama(List<Guid> vinaIds);


    }
}
