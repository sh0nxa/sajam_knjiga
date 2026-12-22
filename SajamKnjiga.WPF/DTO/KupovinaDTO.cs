using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.DTO;

// Red u tabeli Kupljene: podaci o knjizi i o samoj kupovini. Samo za prikaz, pa nema validaciju.
public class KupovinaDTO
{
    public int Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Naziv { get; set; } = string.Empty;
    public DateOnly Datum { get; set; }
    public int Ocena { get; set; }
    public double Cena { get; set; }

    public KupovinaDTO()
    {
    }

    public KupovinaDTO(Kupovina kupovina)
    {
        Id = kupovina.Id;
        Datum = kupovina.DatumKupovine;
        Ocena = kupovina.Ocena;

        if (kupovina.Knjiga != null)
        {
            Isbn = kupovina.Knjiga.Isbn;
            Naziv = kupovina.Knjiga.Naziv;
            Cena = kupovina.Knjiga.Cena;
        }
    }
}