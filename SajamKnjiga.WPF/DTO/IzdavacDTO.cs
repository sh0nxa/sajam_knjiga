using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO;

// Za sada samo za izbor izdavaca u dijalogu za knjigu, pa nema validaciju ni izmjenu
public class IzdavacDTO
{
    public int Id { get; set; }
    public string Sifra { get; set; } = string.Empty;
    public string Naziv { get; set; } = string.Empty;

    public IzdavacDTO()
    {
    }

    public IzdavacDTO(Izdavac izdavac)
    {
        Id = izdavac.Id;
        Sifra = izdavac.Sifra;
        Naziv = izdavac.Naziv;
    }
}