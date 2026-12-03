using System;
using System.Collections.Generic;
using System.Text;

namespace Makerlab
{
    public enum Rol
    {
        Student,
        Medewerker,
        Labbeheerder
    }
    public class Gebruiker
    {
        public string Name { get; protected set; } // Only set during init.
        public int Id { get; protected set; } // Only set during init.
        private List<Reservering> _reserveringen = new List<Reservering>();
        public IReadOnlyList<Reservering> Reserveringen {  get { return _reserveringen; } }
        public Rol Rol { get; private set; }
    }
}
