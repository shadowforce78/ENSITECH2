using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using VigenereGui.Models;

namespace VigenereGui.Views;

// Vue : affiche ce que le contrôleur demande, remonte les actions de l'utilisateur. Aucune logique de chiffrement.
public partial class MainWindow : Window
{
    static readonly IBrush Ligne = Brushes.Gold, Colonne = Brushes.Cyan, Case = Brushes.LimeGreen;

    public event Action<string, string, bool, double>? LancerDemande; // texte, clé, déchiffrer, délai ms

    readonly Border[,] cases = new Border[26, 26];
    readonly Border[] teteLig = new Border[26], teteCol = new Border[26];
    int r0 = -1, c0 = -1;

    public MainWindow() => InitializeComponent();

    void OnLancer(object? sender, RoutedEventArgs e) =>
        LancerDemande?.Invoke(TexteBox.Text ?? "", CleBox.Text ?? "", DechiffrerRadio.IsChecked == true, DelaiSlider.Value);

    public void Construire(char[,] table)
    {
        Table.Children.Add(new Border()); // coin vide
        for (int c = 0; c < 26; c++) Table.Children.Add(teteCol[c] = Cellule((char)('a' + c), true));
        for (int r = 0; r < 26; r++)
        {
            Table.Children.Add(teteLig[r] = Cellule((char)('a' + r), true));
            for (int c = 0; c < 26; c++) Table.Children.Add(cases[r, c] = Cellule(table[r, c], false));
        }
    }

    public void Reinitialiser()
    {
        Efface();
        Erreur.Text = Info.Text = Resultat.Text = "";
    }

    public void MontreErreur(string message) => Erreur.Text = message;

    // etape == null : terminé, on montre le résultat complet.
    public void Montre(Deroule d, Etape? etape)
    {
        Efface();
        if (etape == null)
        {
            Lignes(d, d.Entree.Length, "");
            Resultat.Text = "Résultat : " + d.Sortie;
            return;
        }
        var (r, c) = (etape.Ligne, etape.Colonne);
        for (int x = 0; x < 26; x++) { Peint(cases[r, x], Ligne); Peint(cases[x, c], Colonne); }
        Peint(teteLig[r], Ligne); Peint(teteCol[c], Colonne); Peint(cases[r, c], Case);
        r0 = r; c0 = c;
        Lignes(d, etape.Index, d.Explication(etape));
    }

    void Efface()
    {
        if (r0 < 0) return;
        for (int x = 0; x < 26; x++) { Peint(cases[r0, x], null); Peint(cases[x, c0], null); }
        Peint(teteLig[r0], null); Peint(teteCol[c0], null);
        r0 = c0 = -1;
    }

    // Trois lignes alignées ; lettre courante surlignée, résultat masqué au-delà de cur.
    void Lignes(Deroule d, int cur, string info)
    {
        string[] noms = d.Dechiffre ? ["Chiffré", "Clé", "Déchiffré"] : ["Texte", "Clé", "Chiffré"];
        string[] src = [d.Entree, d.Cle, d.Sortie];
        IBrush[] coul = [Colonne, Ligne, Case];
        TextBlock[] zones = [Ligne0, Ligne1, Ligne2];
        for (int l = 0; l < 3; l++)
        {
            zones[l].Inlines!.Clear();
            zones[l].Inlines!.Add(new Run(noms[l].PadRight(10) + ": "));
            for (int j = 0; j < d.Entree.Length; j++)
            {
                bool lettre = char.IsAsciiLetter(d.Entree[j]);
                string t = (l == 2 && lettre && j > cur ? '·' : src[l][j]) + " ";
                zones[l].Inlines!.Add(j == cur && lettre
                    ? new Run(t) { Background = coul[l], Foreground = Brushes.Black }
                    : new Run(t));
            }
        }
        Info.Text = info;
    }

    static Border Cellule(char lettre, bool tete) => new()
    {
        Child = new TextBlock
        {
            Text = lettre.ToString(),
            Opacity = tete ? 0.5 : 1,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        },
    };

    static void Peint(Border b, IBrush? fond)
    {
        b.Background = fond;
        ((TextBlock)b.Child!).Foreground = fond == null ? null : Brushes.Black;
    }
}
