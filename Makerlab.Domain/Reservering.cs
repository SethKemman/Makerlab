namespace Makerlab.Domain
{
    public class Reservering
    {
        public string ID { get; init; }

        public Gebruiker Reserveerder { get; init; }

        public Apparaat Apparaat { get; init; }

        public DateTime ReserveringStart { get; protected set; }
        public DateTime ReserveringEinde { get; protected set; }
        public TimeSpan ReserveringsDuur {  get; protected set; }

        private static void ValideerEisen(Apparaat Apparaat, Gebruiker Gebruiker, TimeSpan ReserveringsDuur)
        {
            if (Apparaat.Status != ApparaatStatus.Beschikbaar)
            {
                throw new ApparaatStatusException(Apparaat);
            }

            if (ReserveringsDuur > Apparaat.MaxSessieDuur)
            {
                throw new MaxSessieDuurOverschredenException(Apparaat);
            }

            if (ReserveringsDuur < TimeSpan.FromSeconds(1))
            {
                throw new NegatieveSessieDuurException(Apparaat, ReserveringsDuur);
            }

        }
        public Reservering(Gebruiker Gebruiker, Apparaat Apparaat, DateTime reserveringStart, DateTime reserveringEinde) // Constructor van reservering
        {
            this.ReserveringsDuur = reserveringEinde.Subtract(reserveringStart);
            ValideerEisen(Apparaat, Gebruiker, this.ReserveringsDuur);
            this.ID = $"{Gebruiker.Id} - {new Random().GetHexString(10, false)}"; // GebruikersID-randomhex
            this.Reserveerder = Gebruiker;
            this.Apparaat = Apparaat;
        }
    }
}
