namespace Makerlab.Domain;

public class Lasersnijder : Apparaat
{
    public Lasersnijder(string name, string locatie)
        : base(name, locatie, TimeSpan.FromHours(2), true)
    {
    }
}