using System;
using System.Security.Cryptography;
using System.Text;

static class Crypto
{
    // Constantes de l'énoncé (valeurs bidon : clé publique/privée d'une même paire partagent le suffixe après '_')
    public const string ClePriveEmetteur = "PRIV_E";
    public const string ClePubliqueEmetteur = "PUB_E";
    public const string ClePriveRecepteur = "PRIV_R";
    public const string ClePubliqueRecepteur = "PUB_R";

    // Simulation de Signer : XOR avec le suffixe de la clé -> Signer(Signer(m, pub), priv) == m
    // ponytail: jouet, pas de vraie crypto asymétrique ; utiliser RSA si besoin réel
    public static string Signer(string message, string cle)
    {
        byte[] k = Encoding.UTF8.GetBytes(cle.Substring(cle.IndexOf('_')));
        byte[] data = Encoding.UTF8.GetBytes(message);
        for (int i = 0; i < data.Length; i++) data[i] ^= k[i % k.Length];
        return Convert.ToBase64String(data);
    }

    public static string Dechiffrer(string message, string cle)
    {
        byte[] k = Encoding.UTF8.GetBytes(cle.Substring(cle.IndexOf('_')));
        byte[] data = Convert.FromBase64String(message);
        for (int i = 0; i < data.Length; i++) data[i] ^= k[i % k.Length];
        return Encoding.UTF8.GetString(data);
    }

    public static string DonnerEmpreinte(string messageAHasher)
    {
        return Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(messageAHasher)));
    }
}

class Program
{
    // "Réseau" simulé
    static string canalMessage = "", canalCode = "";

    // ---------- Exercice 1 ----------
    static void EmetteurVersRecepteur(string messageEnClair)
    {
        // chiffré avec la clé publique du récepteur : seul lui peut le lire
        string messageEnSecurite = Crypto.Signer(messageEnClair, Crypto.ClePubliqueRecepteur);
        canalMessage = messageEnSecurite; // Envoyer
    }

    static string RetournerMessageEnClair(string messageEnSecurite)
    {
        // déchiffré avec la clé privée du récepteur
        return Crypto.Dechiffrer(messageEnSecurite, Crypto.ClePriveRecepteur);
    }

    // ---------- Exercice 2 ----------
    static void EmetteurVersRecepteurSecurise(string messageEnClair)
    {
        string messageEnSecurite = Crypto.Signer(messageEnClair, Crypto.ClePubliqueRecepteur);
        string codeDeControle = Crypto.DonnerEmpreinte(messageEnClair);
        canalMessage = messageEnSecurite; // EnvoyerEnSecurite
        canalCode = codeDeControle;
    }

    static string RetournerMessageEnClairSecurise(string messageEnSecurite, string codeDeControleRecu)
    {
        string messageEnClair = Crypto.Dechiffrer(messageEnSecurite, Crypto.ClePriveRecepteur);
        string codeDeControlePourVerif = Crypto.DonnerEmpreinte(messageEnClair);
        if (codeDeControlePourVerif == codeDeControleRecu)
            return messageEnClair;
        else
            return "Donnée reçue non intègre";
    }

    public static void Main(string[] args)
    {
        Console.Write("Message à transmettre ? ");
        string msg = Console.ReadLine() ?? "";

        EmetteurVersRecepteur(msg);
        Console.WriteLine("Ex1 - message sécurisé : " + canalMessage);
        Console.WriteLine("Ex1 - message en clair : " + RetournerMessageEnClair(canalMessage));

        EmetteurVersRecepteurSecurise(msg);
        Console.WriteLine("Ex2 - message reçu     : " + RetournerMessageEnClairSecurise(canalMessage, canalCode));

        // message altéré en route -> doit être rejeté
        string altere = Crypto.Signer(msg + "!", Crypto.ClePubliqueRecepteur);
        Console.WriteLine("Ex2 - message altéré   : " + RetournerMessageEnClairSecurise(altere, canalCode));
    }
}
