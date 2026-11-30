using System;
using System.Collections.Generic;
using System.Text;

namespace Makerlab
{
    public abstract class ReserveringException : Exception
    {
        protected ReserveringException(string message) : base(message) { }
    }

    public class ApparaatStatusException : ReserveringException
    {
        public ApparaatStatusException(Apparaat apparaat) : base($"{apparaat.Name} is niet beschikbaar. Apparaat status: {apparaat.Status}") { }
    }
}
