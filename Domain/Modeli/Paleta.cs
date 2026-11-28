using Domain.Enumeracije;
using System;
using System.Collections.Generic;

namespace Domain.Modeli
{
    public class Paleta
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Sifra { get; set; } = string.Empty;
        public string AdresaOdredista { get; set; } = string.Empty;

        public Guid VinskiPodrumId { get; set; } = Guid.Empty;

        public List<Guid> VinaIds { get; set; } = new List<Guid>();

        public StatusPalete Status { get; set; }

        public Paleta() { }

        public Paleta(string sifra, string adresaOdredista, Guid vinskiPodrumId, List<Guid> vinaIds, StatusPalete status)
        {
            Sifra = sifra;
            AdresaOdredista = adresaOdredista;
            VinskiPodrumId = vinskiPodrumId;
            VinaIds = vinaIds;
            Status = status;
        }
    }
}
