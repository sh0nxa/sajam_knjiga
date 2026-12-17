using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO;

// Za izbor u dijalogu za knjigu i za prozor Izdavaci. Samo za prikaz, pa nema validaciju.
public class IzdavacDTO
{
    public int Id { get; set; }
    public string Sifra { get; set; } = string.Empty;
    public string Naziv { get; set; } = string.Empty;
    public string Sef { get; set; } = string.Empty;
    public IzdavacDTO()
    {
    }

    public IzdavacDTO(Izdavac izdavac)
    {
        Id = izdavac.Id;
        Sifra = izdavac.Sifra;
        Naziv = izdavac.Naziv;
        Sef = izdavac.Sef == null ? "-" : $"{izdavac.Sef.Ime} {izdavac.Sef.Prezime}";
    }
}