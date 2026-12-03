using System;
using System.Collections.Generic;
using System.Text;

namespace Makerlab
{
    public class Reservering
    {
        public string ID { get; init; }

        public Gebruiker Reserveerder { get; init; }

        public Apparaat Apparaat { get; init; }

        public DateTime ReserveringStart { get; protected set; }
        public DateTime ReserveringEinde { get; protected set; }

        public TimeSpan ReserveringsDuur {  get; protected set; }

        private static void ValideerEisen(Apparaat Apparaat, Gebruiker Gebruiker)
        {
            if (Apparaat.Status != ApparaatStatus.Beschikbaar)
            {
                throw new ApparaatStatusException(Apparaat);
            }
        }
        public Reservering(Gebruiker Gebruiker, Apparaat Apparaat) // Constructor van reservering
        {
            ValideerEisen(Apparaat, Gebruiker);
            this.ID = $"{Gebruiker.Id} - {new Random().GetHexString(10, false)}"; // GebruikersID-randomhex
            this.Reserveerder = Gebruiker;
            this.Apparaat = Apparaat;
        }
    }
}
