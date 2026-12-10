namespace VigenereGui.Models;

public record Etape(int Index, int Ligne, int Colonne);

// Modèle : un chiffrement/déchiffrement déroulé lettre par lettre (aucune dépendance à l'UI).
public class Deroule
{
    public string Entree { get; }
    public string Cle { get; }    // clé répétée sous l'entrée
    public string Sortie { get; }
    public bool Dechiffre { get; }
    int i = -1;

    public Deroule(Vigenere v, string texte, string cle, bool dechiffre)
    {
        Dechiffre = dechiffre;
        Sortie = (dechiffre ? v.Dechiffrer(texte, cle) : v.Chiffrer(texte, cle)).ToLower();
        Cle = v.SuperposeKey(cle, texte).ToLower();
        Entree = texte.ToLower();
    }

    // Prochaine lettre à traiter, null quand c'est fini.
    public Etape? Suivante()
    {
        do i++; while (i < Entree.Length && !char.IsAsciiLetter(Entree[i]));
        if (i >= Entree.Length) return null;
        return new Etape(i, Cle[i] - 'a', (Dechiffre ? Sortie[i] : Entree[i]) - 'a');
    }

    public string Explication(Etape e)
    {
        char clair = Dechiffre ? Sortie[e.Index] : Entree[e.Index];
        char chiffre = Dechiffre ? Entree[e.Index] : Sortie[e.Index];
        return $"ligne '{Cle[e.Index]}' (clé)  ×  colonne '{clair}' (clair)  →  '{chiffre}' (chiffré)";
    }
}
