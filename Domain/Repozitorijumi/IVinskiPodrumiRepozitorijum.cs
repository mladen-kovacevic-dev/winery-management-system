using Domain.Modeli;
using System;
using System.Collections.Generic;

namespace Domain.Repozitorijumi
{
    public interface IVinskiPodrumiRepozitorijum
    {
        public VinskiPodrum DodajVinskiPodrum(VinskiPodrum podrum);
        public VinskiPodrum PronadjiVinskiPodrumPoId(Guid id);
        public IEnumerable<VinskiPodrum> SviVinskiPodrumi();
    }
}
