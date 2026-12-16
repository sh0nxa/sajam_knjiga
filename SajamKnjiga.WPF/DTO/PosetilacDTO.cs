using System.ComponentModel;
using System.Text.RegularExpressions;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO;

// Po uzoru na VehicleDTO iz MVCExample (vjezbe 7) i ValidationExample (vjezbe 8).
// Prozor ne radi direktno sa modelom nego sa DTO-om: DTO javlja izmjene prikazu
// (INotifyPropertyChanged) i provjerava unos (IDataErrorInfo).
// Adresa je razvucena u polja jer se unosi u istom dijalogu kao posjetilac.
public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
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

    private string kontaktTelefon = string.Empty;
    public string KontaktTelefon
    {
        get { return kontaktTelefon; }
        set { if (value != kontaktTelefon) { kontaktTelefon = value; OnPropertyChanged("KontaktTelefon"); } }
    }

    private string email = string.Empty;
    public string Email
    {
        get { return email; }
        set { if (value != email) { email = value; OnPropertyChanged("Email"); } }
    }

    private string brojClanskeKarte = string.Empty;
    public string BrojClanskeKarte
    {
        get { return brojClanskeKarte; }
        set { if (value != brojClanskeKarte) { brojClanskeKarte = value; OnPropertyChanged("BrojClanskeKarte"); } }
    }

    private string trenutnaGodinaClanstva = "1";
    public string TrenutnaGodinaClanstva
    {
        get { return trenutnaGodinaClanstva; }
        set { if (value != trenutnaGodinaClanstva) { trenutnaGodinaClanstva = value; OnPropertyChanged("TrenutnaGodinaClanstva"); } }
    }

    private StatusPosetioca status = StatusPosetioca.Redovan;
    public StatusPosetioca Status
    {
        get { return status; }
        set { if (value != status) { status = value; OnPropertyChanged("Status"); } }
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

    // za prikaz adrese
    public string AdresaTekst
    {
        get { return string.IsNullOrEmpty(ulica) ? string.Empty : $"{ulica} {broj}, {grad}, {drzava}"; }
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
                    if (DatumRodjenja == null) return "Datum rodjenja je obavezan.";
                    if (DatumRodjenja > DateTime.Today) return "Datum rodjenja ne moze biti u buducnosti.";
                    return string.Empty;
                case "KontaktTelefon":
                    if (string.IsNullOrWhiteSpace(KontaktTelefon)) return "Polje je obavezno.";
                    if (!TelefonRegex.IsMatch(KontaktTelefon)) return "Telefon nije ispravan (npr. 064 123 4567).";
                    return string.Empty;
                case "Email":
                    if (string.IsNullOrWhiteSpace(Email)) return "Polje je obavezno.";
                    if (!EmailRegex.IsMatch(Email)) return "E-mail nije ispravan (npr. ime@domen.com).";
                    return string.Empty;
                case "BrojClanskeKarte": return ProvjeriTekst(BrojClanskeKarte);
                case "TrenutnaGodinaClanstva":
                    if (!int.TryParse(TrenutnaGodinaClanstva, out int godina)) return "Unesite ceo broj.";
                    if (godina < 1) return "Godina clanstva mora biti najmanje 1.";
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
        "Ime", "Prezime", "DatumRodjenja", "KontaktTelefon", "Email", "BrojClanskeKarte",
        "TrenutnaGodinaClanstva", "Ulica", "Broj", "Grad", "Drzava"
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

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac)
    {
        Id = posetilac.Id;
        ime = posetilac.Ime;
        prezime = posetilac.Prezime;
        datumRodjenja = posetilac.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
        kontaktTelefon = posetilac.KontaktTelefon;
        email = posetilac.Email;
        brojClanskeKarte = posetilac.BrojClanskeKarte;
        trenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva.ToString();
        status = posetilac.Status;

        if (posetilac.Adresa != null)
        {
            ulica = posetilac.Adresa.Ulica;
            broj = posetilac.Adresa.Broj;
            grad = posetilac.Adresa.Grad;
            drzava = posetilac.Adresa.Drzava;
        }
    }

    // Poziva se samo kad je IsValid true, pa datum sigurno nije null.
    // AdresaId postavlja kontroler, zato ovdje ide 0.
    public Posetilac ToPosetilac()
    {
        Posetilac posetilac = new Posetilac(ime, prezime, DateOnly.FromDateTime(datumRodjenja!.Value),
            kontaktTelefon, email, brojClanskeKarte, int.Parse(trenutnaGodinaClanstva), status, 0);
        posetilac.Id = Id;
        return posetilac;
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