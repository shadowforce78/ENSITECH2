using System;
using System.Globalization;

namespace ClaseAbstraite
{
    public abstract class Intervention
    {
        public string Client { get; }

        protected Intervention(string client)
        {
            Client = client;
        }

        public abstract decimal CalculerTarif();

        public void AfficherRecapitulatif()
        {
            Console.WriteLine($"Client : {Client} - Tarif : {CalculerTarif().ToString("C", CultureInfo.GetCultureInfo("fr-FR"))}");
        }
    }
}
