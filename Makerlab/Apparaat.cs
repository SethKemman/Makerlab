using System;
using System.Collections.Generic;
using System.Text;

namespace Makerlab
{
    public enum Status
    {
        Beschikbaar,
        InOnderhoud,
        Defect
    }
    public abstract class Apparaat
    {
        public string Name { get; protected set; } // Only set during init.

        public string LocatieInHetLab { get; protected set; }

        public Status Status { get; protected set; }

        public int MaxSessieDuur {  get; protected set; } //Set during init

        public bool CertificaatVereist { get; protected set; }
        
        public int BerekenKosten()
        {
            throw new NotImplementedException();
        }
    }
}
