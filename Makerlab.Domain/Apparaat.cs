namespace Makerlab.Domain
{
    public enum ApparaatStatus
    {
        Beschikbaar,
        InOnderhoud,
        Defect
    }
    public abstract class Apparaat
    {
        public string Name { get; protected set; } // Set during init.

        public string Locatie { get; protected set; } // Set during init.

        public ApparaatStatus Status { get; protected set; }

        public TimeSpan MaxSessieDuur {  get; protected set; } //Set during init

        public bool CertificaatVereist { get; protected set; } //Set during init
        
        public bool IsVerhuurd { get; protected set; }
        
        public int BerekenKosten()
        {
            throw new NotImplementedException();
        }

        protected Apparaat(string name, string locatie, TimeSpan maxSessieDuur, bool certificaatVereist)
        {
            this.Name = name;
            this.Locatie = locatie;
            this.MaxSessieDuur = maxSessieDuur;
            this.CertificaatVereist = certificaatVereist;
            this.Status = ApparaatStatus.InOnderhoud; // Standaard InOnderhoud als apparaat nog niet is opgesteld.
            this.IsVerhuurd = false;
        }
    }
}
