using Domain.Modeli;
using System;
using System.Collections.Generic;

namespace Domain.Repozitorijumi
{
    public interface IFaktureRepozitorijum
    {
        public Faktura DodajFakturu(Faktura faktura);
        public Faktura PronadjiFakturuPoId(Guid id);
        public IEnumerable<Faktura> SveFakture();
    }
}
