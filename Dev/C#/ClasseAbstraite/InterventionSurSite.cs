namespace ClaseAbstraite
{
    public class InterventionSurSite : Intervention
    {
        private readonly int _duree;

        public InterventionSurSite(string client, int duree) : base(client)
        {
            _duree = duree;
        }

        public override decimal CalculerTarif() => 30m + _duree * 1.50m;
    }
}
