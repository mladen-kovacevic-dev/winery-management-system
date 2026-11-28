using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.ProizvodnjaVinaServisi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests.Services.ProizvodnjaVinaServisi
{
    [TestFixture]
    public class ProizvodnjaVinaServisTests
    {
        private Mock<IVinogradarstvoServis> _vinogradarstvoServis;
        private Mock<IVinaRepozitorijum> _vinaRepo;
        private Mock<ILoggerServis> _logger;
        private ProizvodnjaVinaServis _servis;

        public ProizvodnjaVinaServisTests()
        {
            _vinogradarstvoServis = new Mock<IVinogradarstvoServis>();
            _vinaRepo = new Mock<IVinaRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _servis = new ProizvodnjaVinaServis( _vinogradarstvoServis.Object, _vinaRepo.Object, _logger.Object);
        }

        [SetUp]
        public void Setup()
        {
            _vinogradarstvoServis = new Mock<IVinogradarstvoServis>();
            _vinaRepo = new Mock<IVinaRepozitorijum>(); _logger = new Mock<ILoggerServis>(); _servis = new ProizvodnjaVinaServis( _vinogradarstvoServis.Object, _vinaRepo.Object, _logger.Object);
        }

        #region ZapocniFermentaciju Tests

        [Test]
        public void ZapocniFermentaciju_NevalidanZahtev_VracaFalseILogujeWarning()
        {
            bool rezultat = _servis.ZapocniFermentaciju("", KategorijaVina.StolnoVino, 0, 0);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Warning("Proizvodnja: neuspeh - nevalidan zahtev."), Times.Once);
        }

        [Test]
        public void ZapocniFermentaciju_NemaDovoljnoLoza_VracaFalseILogujeError()
        {
            _vinogradarstvoServis.Setup(x => x.OberiLozeJedneSorte(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<VinovaLoza>()); 

            _vinogradarstvoServis.Setup(x => x.PosadiNovuLozu(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>())).Returns(new VinovaLoza()); 

            bool rezultat = _servis.ZapocniFermentaciju("Merlo", KategorijaVina.StolnoVino, 10, 0.75);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Error("Proizvodnja: neuspeh - nije obezbedjen potreban broj loza."), Times.Once);
        }

        [Test]
        public void ZapocniFermentaciju_NijednoVinoSacuvano_VracaFalseILogujeError()
        {
            var loza = new VinovaLoza("Merlo", 15.0, 2018, "Fruska gora", FazaZrelosti.Obrana);

            _vinogradarstvoServis.Setup(x => x.OberiLozeJedneSorte(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<VinovaLoza> { loza });

            _vinaRepo.Setup(x => x.DodajVino(It.IsAny<Vino>())).Returns(new Vino()); // nije sačuvano

            bool rezultat = _servis.ZapocniFermentaciju("Merlo", KategorijaVina.StolnoVino, 1, 0.75);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Error("Proizvodnja: neuspeh - nijedno vino nije sacuvano."), Times.Once);
        }


        [Test]
        public void ZapocniFermentaciju_Uspesno_VracaTrueILogujeInfo()
        {
            var loza = new VinovaLoza("Merlo", 15.0, 2018, "Fruska gora", FazaZrelosti.Obrana);

            _vinogradarstvoServis.Setup(x => x.OberiLozeJedneSorte(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<VinovaLoza> { loza, loza });

            _vinaRepo.Setup(x => x.DodajVino(It.IsAny<Vino>())).Returns(new Vino("Merlo", KategorijaVina.StolnoVino, 0.75, "VN-2025-1", loza.Id, DateTime.Now, 1200));

            bool rezultat = _servis.ZapocniFermentaciju("Merlo", KategorijaVina.StolnoVino, 2, 0.75);

            Assert.That(rezultat, Is.True);
            _logger.Verify(x => x.Info(It.Is<string>(msg => msg.Contains("Proizvodnja: uspesno zavrseno"))), Times.Once);
        }

        [Test]
        public void ZapocniFermentaciju_Izuzetak_LogujeErrorIVracaFalse()
        {
            _vinogradarstvoServis.Setup(x => x.OberiLozeJedneSorte(It.IsAny<string>(), It.IsAny<int>())).Throws(new Exception("Test exception"));

            bool rezultat = _servis.ZapocniFermentaciju("Merlo", KategorijaVina.StolnoVino, 5, 0.75);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Error("Proizvodnja: greska tokom fermentacije/proizvodnje vina."), Times.Once);
        }

        #endregion

        #region PreuzmiProizvedenaVina Tests

        [Test]
        public void PreuzmiProizvedenaVina_Uspesno_VracaListu()
        {
            var vina = new List<Vino>
            {
                new Vino("Vino1", KategorijaVina.StolnoVino, 0.75, "VN-1", Guid.NewGuid(), DateTime.Now, 1000)
            };

            _vinaRepo.Setup(x => x.SvaVina()).Returns(vina);

            var rezultat = _servis.PreuzmiProizvedenaVina().ToList();

            Assert.That(rezultat.Count, Is.EqualTo(1));
            _logger.Verify(x => x.Info("Proizvodnja: preuzmi proizvedena vina."), Times.Once);
        }

        [Test]
        public void PreuzmiProizvedenaVina_Izuzetak_LogujeErrorIVracaPraznuListu()
        {
            _vinaRepo.Setup(x => x.SvaVina()).Throws(new Exception("Test exception"));

            var rezultat = _servis.PreuzmiProizvedenaVina();

            Assert.That(rezultat, Is.Empty);
            _logger.Verify(x => x.Error("Proizvodnja: greska pri preuzimanju proizvedenih vina."), Times.Once);
        }

        #endregion

        [TearDown]
        public void TearDown()
        {
            _vinogradarstvoServis = null!;
            _vinaRepo = null!;
            _logger = null!;
            _servis = null!;
        }
    }
}
