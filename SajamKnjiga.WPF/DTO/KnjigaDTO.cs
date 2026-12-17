using System.ComponentModel;
using System.Globalization;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO;

// Isti sablon kao PosetilacDTO.
// Brojevi su ovdje string jer se unose u TextBox: tako DTO vidi i neispravan unos ("abc"),
// prijavi gresku i iskljuci dugme Potvrdi.
public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int Id { get; set; }

    private string isbn = string.Empty;
    public string Isbn
    {
        get { return isbn; }
        set { if (value != isbn) { isbn = value; OnPropertyChanged("Isbn"); } }
    }

    private string naziv = string.Empty;
    public string Naziv
    {
        get { return naziv; }
        set { if (value != naziv) { naziv = value; OnPropertyChanged("Naziv"); } }
    }

    private string zanr = string.Empty;
    public string Zanr
    {
        get { return zanr; }
        set { if (value != zanr) { zanr = value; OnPropertyChanged("Zanr"); } }
    }

    private string godinaIzdanja = string.Empty;
    public string GodinaIzdanja
    {
        get { return godinaIzdanja; }
        set { if (value != godinaIzdanja) { godinaIzdanja = value; OnPropertyChanged("GodinaIzdanja"); } }
    }

    private string cena = string.Empty;
    public string Cena
    {
        get { return cena; }
        set { if (value != cena) { cena = value; OnPropertyChanged("Cena"); } }
    }

    // Cijena kao broj, za tabelu: da se sortira po vrijednosti, a ne po slovima
    public double CenaBroj
    {
        get { return ProcitajCenu(cena, out double broj) ? broj : 0; }
    }

    private string brojStrana = string.Empty;
    public string BrojStrana
    {
        get { return brojStrana; }
        set { if (value != brojStrana) { brojStrana = value; OnPropertyChanged("BrojStrana"); } }
    }

    // null = knjiga nema izdavaca
    private int? izdavacId;
    public int? IzdavacId
    {
        get { return izdavacId; }
        set { if (value != izdavacId) { izdavacId = value; OnPropertyChanged("IzdavacId"); } }
    }

    // Puni ih dijalog, a kontroler pravi veze knjiga-autor
    private List<int> autorIds = new();
    public List<int> AutorIds
    {
        get { return autorIds; }
        set { autorIds = value; OnPropertyChanged("AutorIds"); }
    }

    // ---------- Validacija ----------

    public string Error => string.Empty;

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case "Isbn": return ProvjeriTekst(Isbn);
                case "Naziv": return ProvjeriTekst(Naziv);
                case "Zanr": return ProvjeriTekst(Zanr);
                case "GodinaIzdanja":
                    if (!int.TryParse(GodinaIzdanja, out int godina)) return "Unesite ceo broj.";
                    if (godina < 1 || godina > DateTime.Now.Year) return $"Godina mora biti između 1 i {DateTime.Now.Year}.";
                    return string.Empty;
                case "Cena":
                    if (!ProcitajCenu(Cena, out double broj)) return "Unesite broj (npr. 990.50).";
                    if (broj < 0) return "Cena ne može biti negativna.";
                    return string.Empty;
                case "BrojStrana":
                    if (!int.TryParse(BrojStrana, out int strane)) return "Unesite ceo broj.";
                    if (strane < 1) return "Broj strana mora biti najmanje 1.";
                    return string.Empty;
                case "IzdavacId":
                    if (IzdavacId == null) return "Izaberite izdavača.";
                    return string.Empty;
                case "AutorIds":
                    if (AutorIds.Count == 0) return "Izaberite bar jednog autora.";
                    return string.Empty;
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

    // Prihvata i decimalnu tacku i zarez, kao konzola. IsFinite odbija "NaN" i "Infinity".
    private static bool ProcitajCenu(string unos, out double broj)
    {
        return double.TryParse(unos.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out broj)
            && double.IsFinite(broj);
    }

    private readonly string[] _validatedProperties =
    {
        "Isbn", "Naziv", "Zanr", "GodinaIzdanja", "Cena", "BrojStrana", "IzdavacId", "AutorIds"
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

    public KnjigaDTO()
    {
    }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        isbn = knjiga.Isbn;
        naziv = knjiga.Naziv;
        zanr = knjiga.Zanr;
        godinaIzdanja = knjiga.GodinaIzdanja.ToString();
        cena = knjiga.Cena.ToString(CultureInfo.InvariantCulture);
        brojStrana = knjiga.BrojStrana.ToString();
        izdavacId = knjiga.IzdavacId;
        autorIds = knjiga.Autori.Select(a => a.Id).ToList();
    }

    // Poziva se samo kad je IsValid true, pa Parse ne moze da pukne
    public Knjiga ToKnjiga()
    {
        Knjiga knjiga = new Knjiga(isbn, naziv, zanr, int.Parse(godinaIzdanja),
            CenaBroj, int.Parse(brojStrana), izdavacId);
        knjiga.Id = Id;
        return knjiga;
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