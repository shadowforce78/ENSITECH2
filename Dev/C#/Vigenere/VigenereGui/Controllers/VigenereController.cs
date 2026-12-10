using Avalonia.Threading;
using VigenereGui.Models;
using VigenereGui.Views;

namespace VigenereGui.Controllers;

// Contrôleur : reçoit les actions de la vue, pilote le modèle, dit à la vue quoi afficher.
public class VigenereController
{
    readonly Vigenere vigenere;
    readonly MainWindow vue;
    readonly DispatcherTimer timer = new();
    Deroule? deroule;

    public VigenereController(Vigenere vigenere, MainWindow vue)
    {
        this.vigenere = vigenere;
        this.vue = vue;
        vue.Construire(vigenere.Table);
        vue.LancerDemande += Lancer;
        timer.Tick += (_, _) => Avance();
    }

    void Lancer(string texte, string cle, bool dechiffre, double delaiMs)
    {
        timer.Stop();
        vue.Reinitialiser();
        try { deroule = new Deroule(vigenere, texte, cle, dechiffre); }
        catch (ArgumentException ex) { vue.MontreErreur(ex.Message); return; }
        timer.Interval = TimeSpan.FromMilliseconds(delaiMs);
        timer.Start();
        Avance();
    }

    void Avance()
    {
        var etape = deroule!.Suivante();
        if (etape == null) timer.Stop();
        vue.Montre(deroule, etape);
    }
}
