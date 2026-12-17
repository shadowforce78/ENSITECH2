using System;
using System.Collections.Generic;
using System.Globalization;

namespace ClaseAbstraite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Intervention> interventions = new List<Intervention>
            {
                new InterventionDistance("Alice", 40),
                new InterventionSurSite("Bob", 60),
                new InterventionSousContrat("Charlie"),
            };

            decimal total = 0;
            foreach (Intervention i in interventions)
            {
                i.AfficherRecapitulatif();
                total += i.CalculerTarif();
            }
            Console.WriteLine($"Total : {total.ToString("C", CultureInfo.GetCultureInfo("fr-FR"))}");
        }
    }
}
