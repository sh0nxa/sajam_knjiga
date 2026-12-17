namespace SajamKnjiga.Core.Services;

// Pomocne metode za pretragu, koriste ih servisi
public static class Pretraga
{
    // "Nikolić, Marko" -> "Nikolić" i "Marko"
    public static string[] RazdvojReci(string upit)
    {
        return upit.Split(',', StringSplitOptions.TrimEntries);
    }

    // Ne pravi razliku izmedju velikih i malih slova
    public static bool Sadrzi(string tekst, string rec)
    {
        return tekst.Contains(rec, StringComparison.OrdinalIgnoreCase);
    }
}