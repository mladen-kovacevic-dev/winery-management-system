using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.PakovanjeServisi;
using System;
using System.Collections.Generic;

namespace Tests.Services.PakovanjeServisi
{
    [TestFixture]
    public class PakovanjeServisTests
    {
        private Mock<IVinaRepozitorijum> _vinaRepo;
        private Mock<IPaleteRepozitorijum> _paleteRepo;
        private Mock<ISkladistenjeServis> _skladistenjeServis;
        private Mock<ILoggerServis> _logger;
        private PakovanjeServis _servis;

        public PakovanjeServisTests()
        {
            _vinaRepo = new Mock<IVinaRepozitorijum>();
            _paleteRepo = new Mock<IPaleteRepozitorijum>();
            _skladistenjeServis = new Mock<ISkladistenjeServis>();
            _logger = new Mock<ILoggerServis>();

            _servis = new PakovanjeServis(_vinaRepo.Object, _paleteRepo.Object, _skladistenjeServis.Object, _logger.Object);
        }

        [SetUp]
        public void Setup()
        {
            _vinaRepo = new Mock<IVinaRepozitorijum>();
            _paleteRepo = new Mock<IPaleteRepozitorijum>();
            _skladistenjeServis = new Mock<ISkladistenjeServis>();
            _logger = new Mock<ILoggerServis>();

            _servis = new PakovanjeServis(_vinaRepo.Object, _paleteRepo.Object, _skladistenjeServis.Object, _logger.Object);
        }

        #region UpakujVinaUPaletu Tests

        [Test]
        public void UpakujVinaUPaletu_NevalidanUlaz_VracaFalseIPraznuPaletu()
        {
            var (uspeh, paleta) = _servis.UpakujVinaUPaletu("", KategorijaVina.StolnoVino, 0, 0, "", Guid.Empty);

            Assert.That(uspeh, Is.False);
            Assert.That(paleta.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Warning("Pakovanje: neuspesno - nevalidan ulaz."), Times.Once);
        }

        [Test]
        public void UpakujVinaUPaletu_NemaDovoljnoVina_VracaFalse()
        {
            _paleteRepo.Setup(x => x.SvePalete()).Returns(new List<Paleta>());
            _vinaRepo.Setup(x => x.SvaVina()).Returns(new List<Vino>()); 

            var (uspeh, paleta) = _servis.UpakujVinaUPaletu("Merlo", KategorijaVina.StolnoVino, 2, 0.75, "Beograd", Guid.NewGuid());

            Assert.That(uspeh, Is.False);
            Assert.That(paleta.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Warning(It.Is<string>(m => m.Contains("nema dovoljno dostupnih vina"))), Times.Once);
        }

        [Test]
        public void UpakujVinaUPaletu_CuvanjePaleteNeuspesno_VracaFalse()
        {
            var vino = new Vino("Merlo", KategorijaVina.StolnoVino, 0.75, "VN-1", Guid.NewGuid(), DateTime.Now, 1000);

            _paleteRepo.Setup(x => x.SvePalete()).Returns(new List<Paleta>());
            _vinaRepo.Setup(x => x.SvaVina()).Returns(new List<Vino> { vino });

            _paleteRepo.Setup(x => x.DodajPaletu(It.IsAny<Paleta>())).Returns(new Paleta()); // prazna paleta

            var (uspeh, paleta) = _servis.UpakujVinaUPaletu("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", Guid.NewGuid());

            Assert.That(uspeh, Is.False);
            Assert.That(paleta.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Error("Pakovanje: neuspesno - cuvanje palete nije uspelo."), Times.Once);
        }

        [Test]
        public void UpakujVinaUPaletu_Izuzetak_LogujeErrorIVracaFalse()
        {
            _paleteRepo.Setup(x => x.SvePalete()).Throws(new Exception("Test exception"));

            var (uspeh, paleta) = _servis.UpakujVinaUPaletu("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", Guid.NewGuid());

            Assert.That(uspeh, Is.False);
            Assert.That(paleta.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Error("Pakovanje: greska tokom pakovanja vina u paletu."), Times.Once);
        }

        #endregion

        #region PosaljiPrvuDostupnuUpakovanuPaletu Tests

        [Test]
        public void PosaljiPrvuDostupnuUpakovanuPaletu_NevalidanUlaz_VracaFalse()
        {
            var (uspeh, paleta) = _servis.PosaljiPrvuDostupnuUpakovanuPaletu("", KategorijaVina.StolnoVino, 0, 0, "", Guid.Empty);

            Assert.That(uspeh, Is.False);
            Assert.That(paleta.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Warning("Pakovanje: slanje neuspesno - nevalidan ulaz."), Times.Once);
        }

        [Test]
        public void PosaljiPrvuDostupnuUpakovanuPaletu_SkladistenjeOdbilo_VracaFalse()
        {
            var paleta = new Paleta("PAL-1", "Beograd", Guid.NewGuid(), new List<Guid> { Guid.NewGuid() }, StatusPalete.Upakovana);

            _paleteRepo.Setup(x => x.SvePalete()).Returns(new List<Paleta> { paleta });
            _skladistenjeServis.Setup(x => x.PrihvatiOtpremljenuPaletu(It.IsAny<Paleta>())).Returns(false);

            var (uspeh, rezultat) = _servis.PosaljiPrvuDostupnuUpakovanuPaletu("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", paleta.VinskiPodrumId);

            Assert.That(uspeh, Is.False);
            Assert.That(rezultat.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Error(It.Is<string>(m => m.Contains("skladistenje nije prihvatilo paletu"))), Times.Once);
        }

        [Test]
        public void PosaljiPrvuDostupnuUpakovanuPaletu_Izuzetak_LogujeErrorIVracaFalse()
        {
            _paleteRepo.Setup(x => x.SvePalete()).Throws(new Exception("Test exception"));

            var (uspeh, paleta) = _servis.PosaljiPrvuDostupnuUpakovanuPaletu("Merlo", KategorijaVina.StolnoVino, 1, 0.75, "Beograd", Guid.NewGuid());

            Assert.That(uspeh, Is.False);
            Assert.That(paleta.Id, Is.EqualTo(Guid.Empty));

            _logger.Verify(x => x.Error("Pakovanje: greska tokom slanja palete."), Times.Once);
        }

        #endregion

        [TearDown]
        public void TearDown()
        {
            _vinaRepo = null!;
            _paleteRepo = null!;
            _skladistenjeServis = null!;
            _logger = null!;
            _servis = null!;
        }
    }
}
