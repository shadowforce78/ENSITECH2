using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace ClaseAbstraite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var interventionTest = new InterventionDistance("Alpha", 40);
            decimal tarifCalcule = interventionTest.CalculerTarif();
            Debug.Assert(tarifCalcule == 40m,
                $"Une intervention à distance de 40 minutes doit coûter 40 €. Tarif calculé : {tarifCalcule} €.");

            // Échec volontaire (section 2) :
            // Debug.Assert(tarifCalcule == 41m,
            //     $"Tarif attendu : 41 €. Tarif calculé : {tarifCalcule} €.");

            // 30 € de forfait + 60 min x 1,50 € = 120 €
            decimal tarifSurSite = new InterventionSurSite("Beta", 60).CalculerTarif();
            Debug.Assert(tarifSurSite == 120m,
                $"Tarif attendu : 120 €. Tarif calculé : {tarifSurSite} €.");

            decimal tarifContrat = new InterventionSousContrat("Gamma").CalculerTarif();
            Debug.Assert(tarifContrat == 0m,
                $"Tarif attendu : 0 €. Tarif calculé : {tarifContrat} €.");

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
