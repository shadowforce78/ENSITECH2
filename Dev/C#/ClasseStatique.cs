using System;

public static class DateUtilitaire
{
    public static int Lejour() { return DateTime.Now.Day; }
    public static int LeMois() { return DateTime.Now.Month; }
    public static int Lannee() { return DateTime.Now.Year; }

    public static string RetournerDateFrancais()
    {
        return DateTime.Now.ToString("dd/MM/yyyy");
    }

    public static string RetournerDateUS()
    {
        return DateTime.Now.ToString("MM/dd/yyyy");
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Date FR : " + DateUtilitaire.RetournerDateFrancais());
        Console.WriteLine("Date US : " + DateUtilitaire.RetournerDateUS());
    }
}
