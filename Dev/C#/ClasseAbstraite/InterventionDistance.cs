namespace ClaseAbstraite
{
    public class InterventionDistance : Intervention
    {
        private readonly int _duree;

        public InterventionDistance(string client, int duree) : base(client)
        {
            _duree = duree;
        }

        public override decimal CalculerTarif() => _duree * 1m;
    }
}
