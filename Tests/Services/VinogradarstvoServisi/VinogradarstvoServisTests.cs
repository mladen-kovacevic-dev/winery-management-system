using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.VinogradarstvoServisi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests.Services.VinogradarstvoServisi
{
    [TestFixture]
    public class VinogradarstvoServisTests
    {
        private Mock<IVinoveLozeRepozitorijum> _vinoveLozeRepo;
        private Mock<ILoggerServis> _logger;
        private VinogradarstvoServis _vinogradarstvoServis;

        public VinogradarstvoServisTests()
        {
            _vinoveLozeRepo = new Mock<IVinoveLozeRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _vinogradarstvoServis = new VinogradarstvoServis(_vinoveLozeRepo.Object, _logger.Object);
        }

        [SetUp]
        public void Setup()
        {
            _vinoveLozeRepo = new Mock<IVinoveLozeRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _vinogradarstvoServis = new VinogradarstvoServis(_vinoveLozeRepo.Object, _logger.Object);
        }

        #region PosadiNovuLozu Tests

        [Test]
        public void PosadiNovuLozu_UspesnoDodavanje_VracaSacuvanuLozu()
        {
            string naziv = "Merlo";
            int godina = 2018;
            string region = "Fruska gora";

            _vinoveLozeRepo
                .Setup(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>()))
                .Returns((VinovaLoza l) => l); 

            var rezultat = _vinogradarstvoServis.PosadiNovuLozu(naziv, godina, region);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(rezultat.Naziv, Is.EqualTo(naziv));
            Assert.That(rezultat.GodinaSadnje, Is.EqualTo(godina));
            Assert.That(rezultat.RegionUzgoja, Is.EqualTo(region));
            Assert.That(rezultat.FazaZrelosti, Is.EqualTo(FazaZrelosti.Posadjena));

            _vinoveLozeRepo.Verify(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>()), Times.Once);

            _logger.Verify(x => x.Info(It.Is<string>(msg => msg.Contains("Vinogradarstvo: sadnja nove loze."))), Times.Once);
            _logger.Verify(x => x.Info(It.Is<string>(msg => msg.Contains("Vinogradarstvo: sadnja uspesna"))), Times.Once);
        }

        [Test]
        public void PosadiNovuLozu_NevalidniPodaci_LogujeWarningIVracaPraznuLozu()
        {
            string naziv = "";          
            int godina = 0;            
            string region = "";        

            var rezultat = _vinogradarstvoServis.PosadiNovuLozu(naziv, godina, region);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));

            _vinoveLozeRepo.Verify(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>()), Times.Never);

            _logger.Verify(x => x.Info(It.IsAny<string>()), Times.Once);
            _logger.Verify(x => x.Warning("Vinogradarstvo: sadnja neuspesna - nevalidni podaci."), Times.Once);
        }

        [Test]
        public void PosadiNovuLozu_RepoVratiPraznuLozu_LogujeErrorIVracaPraznuLozu()
        {
            string naziv = "Merlo";
            int godina = 2018;
            string region = "Fruska gora";

            var prazna = new VinovaLoza();
            prazna.Id = Guid.Empty;

            _vinoveLozeRepo.Setup(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>())).Returns(prazna);

            var rezultat = _vinogradarstvoServis.PosadiNovuLozu(naziv, godina, region);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Error("Vinogradarstvo: cuvanje loze neuspesno."), Times.Once);
        }

        [Test]
        public void PosadiNovuLozu_Izuzetak_LogujeErrorIVracaPraznuLozu()
        {
            _vinoveLozeRepo.Setup(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>())).Throws(new Exception("Test exception"));

            var rezultat = _vinogradarstvoServis.PosadiNovuLozu("Merlo", 2018, "Fruska gora");

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));
            _logger.Verify(x => x.Error("Vinogradarstvo: greska tokom sadnje loze."), Times.Once);
        }

        #endregion

        #region PromeniNivoSeceraZaProcenat Tests

        [Test]
        public void PromeniNivoSeceraZaProcenat_UspesnoAzuriranje_VracaLozuSaNovimNivoom()
        {
            var loza = new VinovaLoza("Merlo", 10.0, 2018, "Fruska gora", FazaZrelosti.Posadjena);
            double procenat = 10.0; 

            double prosliNivo = loza.NivoSecera;
            double prosledjenRepoNivo = 0;

            _vinoveLozeRepo.Setup(x => x.AzurirajNivoSecera(loza.Id, It.IsAny<double>())).Callback<Guid, double>((id, novi) => prosledjenRepoNivo = novi).Returns(true);

            var rezultat = _vinogradarstvoServis.PromeniNivoSeceraZaProcenat(loza, procenat);

            Assert.That(rezultat, Is.Not.Null);
            Assert.That(rezultat.Id, Is.EqualTo(loza.Id));
            Assert.That(rezultat.NivoSecera, Is.GreaterThan(prosliNivo));
            Assert.That(rezultat.NivoSecera, Is.EqualTo(prosledjenRepoNivo));

            _vinoveLozeRepo.Verify(x => x.AzurirajNivoSecera(loza.Id, It.IsAny<double>()), Times.Once);
            _logger.Verify(x => x.Info("Vinogradarstvo: nivo secera azuriran."), Times.Once);
        }

        [Test]
        public void PromeniNivoSeceraZaProcenat_NevalidniUlazi_LogujeWarningIVracaPraznuLozu()
        {
            var prazna = new VinovaLoza();
            prazna.Id = Guid.Empty;

            var rezultat = _vinogradarstvoServis.PromeniNivoSeceraZaProcenat(prazna, 10.0);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));
            _logger.Verify(x => x.Warning("Vinogradarstvo: promena secera neuspesna."), Times.Once);
            _vinoveLozeRepo.Verify(x => x.AzurirajNivoSecera(It.IsAny<Guid>(), It.IsAny<double>()), Times.Never);
        }

        [Test]
        public void PromeniNivoSeceraZaProcenat_AzuriranjeNeuspesno_LogujeErrorIVracaPraznuLozu()
        {
            var loza = new VinovaLoza("Merlo", 10.0, 2018, "Fruska gora", FazaZrelosti.Posadjena);

            _vinoveLozeRepo.Setup(x => x.AzurirajNivoSecera(loza.Id, It.IsAny<double>())).Returns(false);

            var rezultat = _vinogradarstvoServis.PromeniNivoSeceraZaProcenat(loza, 10.0);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));
            _logger.Verify(x => x.Error("Vinogradarstvo: azuriranje secera neuspesno."), Times.Once);
        }

        [Test]
        public void PromeniNivoSeceraZaProcenat_Izuzetak_LogujeErrorIVracaPraznuLozu()
        {
            var loza = new VinovaLoza("Merlo", 10.0, 2018, "Fruska gora", FazaZrelosti.Posadjena);

            _vinoveLozeRepo.Setup(x => x.AzurirajNivoSecera(It.IsAny<Guid>(), It.IsAny<double>())).Throws(new Exception("Test exception"));

            var rezultat = _vinogradarstvoServis.PromeniNivoSeceraZaProcenat(loza, 10.0);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));
            _logger.Verify(x => x.Error("Vinogradarstvo: greska pri promeni secera."), Times.Once);
        }

        #endregion

        #region OberiLozeJedneSorte Tests

        [Test]
        public void OberiLozeJedneSorte_PostojeSpremneLoze_VracaListuObranih()
        {
            string naziv = "Merlo";
            int broj = 2;

            var l1 = new VinovaLoza(naziv, 15.0, 2018, "Fruska gora", FazaZrelosti.SpremnaZaBerbu);
            var l2 = new VinovaLoza(naziv, 16.0, 2019, "Fruska gora", FazaZrelosti.SpremnaZaBerbu);
            var l3 = new VinovaLoza("Chardonnay", 14.0, 2017, "Burgundija", FazaZrelosti.SpremnaZaBerbu);

            _vinoveLozeRepo.Setup(x => x.SveVinoveLoze()).Returns(new List<VinovaLoza> { l1, l2, l3 });

            _vinoveLozeRepo.Setup(x => x.AzurirajFazuZrelosti(It.IsAny<Guid>(), It.IsAny<FazaZrelosti>())).Returns(true);

            var rezultat = _vinogradarstvoServis.OberiLozeJedneSorte(naziv, broj).ToList();

            Assert.That(rezultat.Count, Is.EqualTo(2));
            Assert.That(rezultat.All(x => x.FazaZrelosti == FazaZrelosti.Obrana), Is.True);

            _vinoveLozeRepo.Verify(x => x.AzurirajFazuZrelosti(It.IsAny<Guid>(), FazaZrelosti.Obrana), Times.Exactly(2));
        }

        [Test]
        public void OberiLozeJedneSorte_NevalidanUlaz_VracaPraznuListu()
        {
            string naziv = "";
            int broj = 0;

            var rezultat = _vinogradarstvoServis.OberiLozeJedneSorte(naziv, broj);

            Assert.That(rezultat, Is.Empty);
            _vinoveLozeRepo.Verify(x => x.SveVinoveLoze(), Times.Never);
        }

        [Test]
        public void OberiLozeJedneSorte_AzuriranjeNeuspesno_VracaPraznuListu()
        {
            string naziv = "Merlo";
            int broj = 1;

            var l1 = new VinovaLoza(naziv, 15.0, 2018, "Fruska gora", FazaZrelosti.SpremnaZaBerbu);

            _vinoveLozeRepo.Setup(x => x.SveVinoveLoze()).Returns(new List<VinovaLoza> { l1 });

            _vinoveLozeRepo.Setup(x => x.AzurirajFazuZrelosti(l1.Id, FazaZrelosti.Obrana)).Returns(false);

            var rezultat = _vinogradarstvoServis.OberiLozeJedneSorte(naziv, broj);

            Assert.That(rezultat, Is.Empty);
        }

        [Test]
        public void OberiLozeJedneSorte_Izuzetak_LogujeErrorIVracaPraznuListu()
        {
            _vinoveLozeRepo.Setup(x => x.SveVinoveLoze()).Throws(new Exception("Test exception"));

            var rezultat = _vinogradarstvoServis.OberiLozeJedneSorte("Merlo", 2);

            Assert.That(rezultat, Is.Empty);
            _logger.Verify(x => x.Error("Vinogradarstvo: greska tokom berbe."), Times.Once);
        }

        #endregion

        #region PosadiLozuZaBalansiranje Tests

        [Test]
        public void PosadiLozuZaBalansiranje_PosadiNovuLozuVratiPraznu_VracaPraznuLozu()
        {
            var prazna = new VinovaLoza();
            prazna.Id = Guid.Empty;

            _vinoveLozeRepo.Setup(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>())).Returns(prazna);

            var rezultat = _vinogradarstvoServis.PosadiLozuZaBalansiranje("Merlo", 2018, "Fruska gora", 12.0);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));
        }

        [Test]
        public void PosadiLozuZaBalansiranje_AzuriranjeNeuspesno_VracaPraznuLozu()
        {
            var sacuvana = new VinovaLoza("Merlo", 10.0, 2018, "Fruska gora", FazaZrelosti.Posadjena);

            _vinoveLozeRepo.Setup(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>())).Returns(sacuvana);

            _vinoveLozeRepo.Setup(x => x.AzurirajNivoSecera(It.IsAny<Guid>(), It.IsAny<double>())).Returns(false);

            var rezultat = _vinogradarstvoServis.PosadiLozuZaBalansiranje(
                "Merlo", 2018, "Fruska gora", 12.0);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));
        }


        [Test]
        public void PosadiLozuZaBalansiranje_Izuzetak_LogujeErrorIVracaPraznuLozu()
        {
            _vinoveLozeRepo.Setup(x => x.DodajVinovuLozu(It.IsAny<VinovaLoza>())).Throws(new Exception("Test exception"));

            var rezultat = _vinogradarstvoServis.PosadiLozuZaBalansiranje(
                "Merlo", 2018, "Fruska gora", 12.0);

            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(
                x => x.Error("Vinogradarstvo: greska tokom sadnje loze."),
                Times.Once
            );
        }


        #endregion

        [TearDown]
        public void TearDown()
        {
            _vinoveLozeRepo = null!;
            _logger = null!;
            _vinogradarstvoServis = null!;
        }
    }
}
