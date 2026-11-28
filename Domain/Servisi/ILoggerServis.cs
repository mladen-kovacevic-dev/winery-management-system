using Domain.Enumeracije;

namespace Domain.Servisi
{
    public interface ILoggerServis
    {
        public bool Evidentiraj(TipEvidencije tip, string poruka);

        public bool Info(string poruka);
        public bool Warning(string poruka);
        public bool Error(string poruka);
    }
}
