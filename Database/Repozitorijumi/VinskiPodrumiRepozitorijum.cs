using Domain.BazaPodataka;
using Domain.Modeli;
using Domain.Repozitorijumi;
using System;
using System.Collections.Generic;

namespace Database.Repozitorijumi
{
    public class VinskiPodrumiRepozitorijum : IVinskiPodrumiRepozitorijum
    {
        private readonly IBazaPodataka bazaPodataka;

        public VinskiPodrumiRepozitorijum(IBazaPodataka baza)
        {
            bazaPodataka = baza;
        }

        public VinskiPodrum DodajVinskiPodrum(VinskiPodrum podrum)
        {
            try
            {
                bazaPodataka.Tabele.VinskiPodrumi.Add(podrum);
                bazaPodataka.SacuvajPromene();
                return podrum;
            }
            catch
            {
                return new VinskiPodrum();
            }
        }

        public VinskiPodrum PronadjiVinskiPodrumPoId(Guid id)
        {
            try
            {
                foreach (var podrum in bazaPodataka.Tabele.VinskiPodrumi)
                    if (podrum.Id == id)
                        return podrum;

                return new VinskiPodrum();
            }
            catch
            {
                return new VinskiPodrum();
            }
        }
        public IEnumerable<VinskiPodrum> SviVinskiPodrumi()
        {
            try
            {
                return bazaPodataka.Tabele.VinskiPodrumi;
            }
            catch
            {
                return new List<VinskiPodrum>();
            }
        }
    }
}
