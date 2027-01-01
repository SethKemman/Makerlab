namespace Makerlab.Domain
{
    public abstract class ReserveringException : Exception
    {
        protected ReserveringException(string message) : base(message) { }
    }

    public class ApparaatStatusException : ReserveringException
    {
        public ApparaatStatusException(Apparaat apparaat) : base($"{apparaat.Name} is niet beschikbaar. Apparaat status: {apparaat.Status}") { }
    }

    public class MaxSessieDuurOverschredenException : ReserveringException
    {
        public MaxSessieDuurOverschredenException(Apparaat apparaat) : base($"{apparaat.Name}'s maximale sessieduur ({apparaat.MaxSessieDuur}) wordt overschreden.") { }
    }

    public class NegatieveSessieDuurException : ReserveringException
    {
        public NegatieveSessieDuurException(Apparaat apparaat, TimeSpan reserveringsDuur ) : base($"Er is sprake van een negatieve sessieduur: {reserveringsDuur}") { }
    }
}
