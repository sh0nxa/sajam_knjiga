using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO;

// Isti sablon kao PosetilacDTO
public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int Id { get; set; }

    private string ime = string.Empty;
    public string Ime
    {
        get { return ime; }
        set { if (value != ime) { ime = value; OnPropertyChanged("Ime"); } }
    }

    private string prezime = string.Empty;
    public string Prezime
    {
        get { return prezime; }
        set { if (value != prezime) { prezime = value; OnPropertyChanged("Prezime"); } }
    }

    private DateTime? datumRodjenja;
    public DateTime? DatumRodjenja
    {
        get { return datumRodjenja; }
        set { if (value != datumRodjenja) { datumRodjenja = value; OnPropertyChanged("DatumRodjenja"); } }
    }

    private string telefon = string.Empty;
    public string Telefon
    {
        get { return telefon; }
        set { if (value != telefon) { telefon = value; OnPropertyChanged("Telefon"); } }
    }

    private string email = string.Empty;
    public string Email
    {
        get { return email; }
        set { if (value != email) { email = value; OnPropertyChanged("Email"); } }
    }

    private string brojLicneKarte = string.Empty;
    public string BrojLicneKarte
    {
        get { return brojLicneKarte; }
        set { if (value != brojLicneKarte) { brojLicneKarte = value; OnPropertyChanged("BrojLicneKarte"); } }
    }

    private string godineIskustva = "0";
    public string GodineIskustva
    {
        get { return godineIskustva; }
        set { if (value != godineIskustva) { godineIskustva = value; OnPropertyChanged("GodineIskustva"); } }
    }

    private string ulica = string.Empty;
    public string Ulica
    {
        get { return ulica; }
        set { if (value != ulica) { ulica = value; OnPropertyChanged("Ulica"); } }
    }

    private string broj = string.Empty;
    public string Broj
    {
        get { return broj; }
        set { if (value != broj) { broj = value; OnPropertyChanged("Broj"); } }
    }

    private string grad = string.Empty;
    public string Grad
    {
        get { return grad; }
        set { if (value != grad) { grad = value; OnPropertyChanged("Grad"); } }
    }

    private string drzava = string.Empty;
    public string Drzava
    {
        get { return drzava; }
        set { if (value != drzava) { drzava = value; OnPropertyChanged("Drzava"); } }
    }

    // za listu autora u dijalogu za knjigu
    public string ImePrezime
    {
        get { return $"{ime} {prezime}"; }
    }

    // ---------- Validacija (vjezbe 8) ----------

    public string Error => string.Empty;

    private static readonly Regex EmailRegex = new Regex(@"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$");
    private static readonly Regex TelefonRegex = new Regex(@"^\+?[0-9 /-]{6,20}$");

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case "Ime": return ProvjeriTekst(Ime);
                case "Prezime": return ProvjeriTekst(Prezime);
                case "DatumRodjenja":
                    if (DatumRodjenja == null) return "Datum rođenja je obavezan.";
                    if (DatumRodjenja > DateTime.Today) return "Datum rođenja ne može biti u budućnosti.";
                    return string.Empty;
                case "Telefon":
                    if (string.IsNullOrWhiteSpace(Telefon)) return "Polje je obavezno.";
                    if (!TelefonRegex.IsMatch(Telefon)) return "Telefon nije ispravan (npr. 064 123 4567).";
                    return string.Empty;
                case "Email":
                    if (string.IsNullOrWhiteSpace(Email)) return "Polje je obavezno.";
                    if (!EmailRegex.IsMatch(Email)) return "E-mail nije ispravan (npr. ime@domen.com).";
                    return string.Empty;
                case "BrojLicneKarte": return ProvjeriTekst(BrojLicneKarte);
                case "GodineIskustva":
                    if (!int.TryParse(GodineIskustva, out int godine)) return "Unesite ceo broj.";
                    if (godine < 0) return "Godine iskustva ne mogu biti negativne.";
                    return string.Empty;
                case "Ulica": return ProvjeriTekst(Ulica);
                case "Broj": return ProvjeriTekst(Broj);
                case "Grad": return ProvjeriTekst(Grad);
                case "Drzava": return ProvjeriTekst(Drzava);
            }
            return string.Empty;
        }
    }

    // Ista pravila kao u konzoli
    private static string ProvjeriTekst(string vrijednost)
    {
        if (string.IsNullOrWhiteSpace(vrijednost)) return "Polje je obavezno.";
        if (vrijednost.Contains('|')) return "Znak '|' nije dozvoljen.";
        return string.Empty;
    }

    private readonly string[] _validatedProperties =
    {
        "Ime", "Prezime", "DatumRodjenja", "Telefon", "Email", "BrojLicneKarte",
        "GodineIskustva", "Ulica", "Broj", "Grad", "Drzava"
    };

    public bool IsValid
    {
        get
        {
            foreach (var property in _validatedProperties)
            {
                if (this[property] != string.Empty)
                    return false;
            }
            return true;
        }
    }

    // ---------- Konverzija model <-> DTO ----------

    public AutorDTO()
    {
    }

    public AutorDTO(Autor autor)
    {
        Id = autor.Id;
        ime = autor.Ime;
        prezime = autor.Prezime;
        datumRodjenja = autor.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
        telefon = autor.Telefon;
        email = autor.Email;
        brojLicneKarte = autor.BrojLicneKarte;
        godineIskustva = autor.GodineIskustva.ToString();

        if (autor.Adresa != null)
        {
            ulica = autor.Adresa.Ulica;
            broj = autor.Adresa.Broj;
            grad = autor.Adresa.Grad;
            drzava = autor.Adresa.Drzava;
        }
    }

    // Poziva se samo kad je IsValid true, pa datum sigurno nije null.
    // AdresaId postavlja kontroler, zato ovdje ide 0.
    public Autor ToAutor()
    {
        Autor autor = new Autor(ime, prezime, DateOnly.FromDateTime(datumRodjenja!.Value),
            telefon, email, brojLicneKarte, int.Parse(godineIskustva), 0);
        autor.Id = Id;
        return autor;
    }

    public Adresa ToAdresa()
    {
        return new Adresa(ulica, broj, grad, drzava);
    }

    // ---------- INotifyPropertyChanged ----------

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Svaka izmjena polja moze promijeniti i IsValid, pa i njega javljamo
        if (name != "IsValid")
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsValid"));
    }
}