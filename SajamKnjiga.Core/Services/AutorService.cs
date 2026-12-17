using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services;

// Autori. Autor koji je sef izdavaca ne smije imati manje od 5 godina iskustva.
public class AutorService
{
    private readonly AutorDao _autorDao;
    private readonly KnjigaAutorDao _knjigaAutorDao;
    private readonly AdresaService _adresaService;
    private readonly IzdavacService _izdavacService;
    private readonly PoveziReferenceService _povezivanje;

    public AutorService(AutorDao autorDao, KnjigaAutorDao knjigaAutorDao, AdresaService adresaService,
        IzdavacService izdavacService, PoveziReferenceService povezivanje)
    {
        _autorDao = autorDao;
        _knjigaAutorDao = knjigaAutorDao;
        _adresaService = adresaService;
        _izdavacService = izdavacService;
        _povezivanje = povezivanje;
    }

    public List<Autor> GetAutori() { return _autorDao.GetAll(); }

    // Jedna rijec: prezime. Dve rijeci: prezime, ime.
    public List<Autor> PretraziAutore(string upit)
    {
        List<Autor> autori = _autorDao.GetAll();
        if (string.IsNullOrWhiteSpace(upit)) return autori;

        string[] reci = Pretraga.RazdvojReci(upit);
        if (reci[0] == string.Empty) return new List<Autor>(); // prva rijec je obavezna

        switch (reci.Length)
        {
            case 1:
                return autori.FindAll(a => Pretraga.Sadrzi(a.Prezime, reci[0]));
            case 2:
                return autori.FindAll(a => Pretraga.Sadrzi(a.Prezime, reci[0])
                    && Pretraga.Sadrzi(a.Ime, reci[1]));
            default:
                return new List<Autor>();
        }
    }


    public Autor DodajAutora(Autor autor)
    {
        Autor novi = _autorDao.Add(autor);
        _povezivanje.PoveziReference();
        return novi;
    }

    // Autor koji je sef ne moze imati manje od 5 godina iskustva
    public Autor? IzmeniAutora(Autor autor)
    {
        if (_izdavacService.IzdavacKomeJeSef(autor.Id) is not null
            && autor.GodineIskustva < IzdavacService.MinGodinaIskustvaZaSefa) return null;

        Autor? izmenjen = _autorDao.Update(autor);
        _povezivanje.PoveziReference();
        return izmenjen;
    }

    // Brise autora, njegove veze sa knjigama i adresu (ako je niko drugi ne koristi).
    // Izdavaci kojima je bio sef ostaju bez sefa.
    public bool ObrisiAutora(int autorId)
    {
        Autor? autor = _autorDao.Remove(autorId);
        if (autor is null) return false;

        _knjigaAutorDao.RemoveByAutor(autorId);
        _izdavacService.UkloniSefa(autorId);
        // ObrisiAdresu sama provjerava da li adresu jos neko koristi
        _adresaService.ObrisiAdresu(autor.AdresaId);

        _povezivanje.PoveziReference();
        return true;
    }
}
