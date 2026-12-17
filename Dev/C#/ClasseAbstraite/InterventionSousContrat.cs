namespace ClaseAbstraite
{
    public class InterventionSousContrat : Intervention
    {
        public InterventionSousContrat(string client) : base(client) { }

        public override decimal CalculerTarif() => 0m;
    }
}
