using Domain.Enumeracije;
using Domain.Modeli;
using Domain.Repozitorijumi;
using Domain.Servisi;
using Moq;
using NUnit.Framework;
using Services.SkladistenjeServisi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Tests.Services.SkladistenjeServisi
{
    [TestFixture]
    public class VinskiPodrumSkladistenjeServisTests
    {
        private Mock<IPaleteRepozitorijum> _paleteRepo;
        private Mock<ILoggerServis> _logger;
        private VinskiPodrumSkladistenjeServis _servis;

        public VinskiPodrumSkladistenjeServisTests()
        {
            _paleteRepo = new Mock<IPaleteRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _servis = new VinskiPodrumSkladistenjeServis(_paleteRepo.Object, _logger.Object);
        }

        [SetUp]
        public void Setup()
        {
            _paleteRepo = new Mock<IPaleteRepozitorijum>();
            _logger = new Mock<ILoggerServis>();
            _servis = new VinskiPodrumSkladistenjeServis(_paleteRepo.Object, _logger.Object);
        }

        #region PrihvatiOtpremljenuPaletu Tests

        [Test]
        public void PrihvatiOtpremljenuPaletu_PaletaNevalidna_LogujeWarningIVracaFalse()
        {
            var paleta = new Paleta(); 
            paleta.Id = Guid.Empty;

            bool rezultat = _servis.PrihvatiOtpremljenuPaletu(paleta);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Warning("VinskiPodrum: prihvatanje neuspesno - paleta je nevalidna."), Times.Once);
        }

        [Test]
        public void PrihvatiOtpremljenuPaletu_PaletaNePostojiURepo_LogujeWarningIVracaFalse()
        {
            var paleta = new Paleta("PAL-1", "Beograd", Guid.NewGuid(), new List<Guid> { Guid.NewGuid() }, StatusPalete.Otpremljena);

            _paleteRepo.Setup(x => x.PronadjiPaletuPoId(paleta.Id)).Returns(new Paleta()); 

            bool rezultat = _servis.PrihvatiOtpremljenuPaletu(paleta);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Warning(It.Is<string>(m => m.Contains("paleta ne postoji u repozitorijumu"))), Times.Once);
        }

        [Test]
        public void PrihvatiOtpremljenuPaletu_PaletaNijeOtpremljena_LogujeWarningIVracaFalse()
        {
            var paleta = new Paleta("PAL-1", "Beograd", Guid.NewGuid(), new List<Guid> { Guid.NewGuid() }, StatusPalete.Otpremljena);

            var izRepo = new Paleta("PAL-1", "Beograd", paleta.VinskiPodrumId, paleta.VinaIds, StatusPalete.Upakovana); 

            izRepo.Id = paleta.Id;

            _paleteRepo.Setup(x => x.PronadjiPaletuPoId(paleta.Id)).Returns(izRepo);

            bool rezultat = _servis.PrihvatiOtpremljenuPaletu(paleta);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Warning(It.Is<string>(m => m.Contains("paleta nije otpremljena"))), Times.Once);
        }

        [Test]
        public void PrihvatiOtpremljenuPaletu_Uspesno_VracaTrueILogujeInfo()
        {
            var paleta = new Paleta("PAL-1", "Beograd", Guid.NewGuid(), new List<Guid> { Guid.NewGuid() }, StatusPalete.Otpremljena);

            var izRepo = new Paleta("PAL-1", "Beograd", paleta.VinskiPodrumId, paleta.VinaIds, StatusPalete.Otpremljena);

            izRepo.Id = paleta.Id;

            _paleteRepo.Setup(x => x.PronadjiPaletuPoId(paleta.Id)).Returns(izRepo);

            bool rezultat = _servis.PrihvatiOtpremljenuPaletu(paleta);

            Assert.That(rezultat, Is.True);
            _logger.Verify(x => x.Info(It.Is<string>(m => m.Contains("VinskiPodrum: paleta prihvacena"))), Times.Once);
        }

        [Test]
        public void PrihvatiOtpremljenuPaletu_Izuzetak_LogujeErrorIVracaFalse()
        {
            var paleta = new Paleta("PAL-1", "Beograd", Guid.NewGuid(), new List<Guid> { Guid.NewGuid() }, StatusPalete.Otpremljena);

            _paleteRepo.Setup(x => x.PronadjiPaletuPoId(It.IsAny<Guid>())).Throws(new Exception("Test exception"));

            bool rezultat = _servis.PrihvatiOtpremljenuPaletu(paleta);

            Assert.That(rezultat, Is.False);
            _logger.Verify(x => x.Error("VinskiPodrum: greska pri prihvatanju otpremljene palete."), Times.Once);
        }

        #endregion

        #region IsporuciPaleteZaProdaju Tests

        [Test]
        public void IsporuciPaleteZaProdaju_NevalidanBrojPaleta_LogujeWarningIVracaPraznuListu()
        {
            // Act
            var rezultat = _servis.IsporuciPaleteZaProdaju(0);

            // Assert
            Assert.That(rezultat, Is.Empty);
            _logger.Verify(
                x => x.Warning("VinskiPodrum: isporuka prekinuta - nevalidan brojPaleta."),
                Times.Once
            );
        }

        [Test]
        public void IsporuciPaleteZaProdaju_NemaOtpremljenihPaleta_LogujeWarningIVracaPraznuListu()
        {
            // Arrange
            var p1 = new Paleta("PAL-1", "Beograd", Guid.NewGuid(),
                new List<Guid> { Guid.NewGuid() }, StatusPalete.Upakovana);

            _paleteRepo
                .Setup(x => x.SvePalete())
                .Returns(new List<Paleta> { p1 });

            // Act
            var rezultat = _servis.IsporuciPaleteZaProdaju(1).ToList();

            // Assert
            Assert.That(rezultat, Is.Empty);
            _logger.Verify(
                x => x.Warning("VinskiPodrum: nema dostupnih otpremljenih paleta za isporuku."),
                Times.Once
            );
        }

        [Test]
        public void IsporuciPaleteZaProdaju_AzuriranjeStatusaNeuspesno_NeDodajePaletu()
        {
            // Arrange
            var p1 = new Paleta("PAL-1", "Beograd", Guid.NewGuid(),
                new List<Guid> { Guid.NewGuid() }, StatusPalete.Otpremljena);

            _paleteRepo
                .Setup(x => x.SvePalete())
                .Returns(new List<Paleta> { p1 });

            _paleteRepo
                .Setup(x => x.AzurirajStatusPalete(p1.Id, StatusPalete.Raspakovana))
                .Returns(false);

            // Act
            var rezultat = _servis.IsporuciPaleteZaProdaju(1).ToList();

            // Assert
            Assert.That(rezultat, Is.Empty);
            _logger.Verify(
                x => x.Error(It.Is<string>(m => m.Contains("status palete nije azuriran"))),
                Times.Once
            );
        }

        [Test]
        public void IsporuciPaleteZaProdaju_Izuzetak_LogujeErrorIVracaPraznuListu()
        {
            // Arrange
            _paleteRepo
                .Setup(x => x.SvePalete())
                .Throws(new Exception("Test exception"));

            // Act
            var rezultat = _servis.IsporuciPaleteZaProdaju(1);

            // Assert
            Assert.That(rezultat, Is.Empty);
            _logger.Verify(
                x => x.Error("VinskiPodrum: greska pri isporuci paleta."),
                Times.Once
            );
        }

        #endregion

        [TearDown]
        public void TearDown()
        {
            _paleteRepo = null!;
            _logger = null!;
            _servis = null!;
        }
    }
}

