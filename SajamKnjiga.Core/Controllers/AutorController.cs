using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controllers;

// Po uzoru na VehiclesController iz MVCExample (vjezbe 7).
public class AutorController
{
    private readonly AutorService _autorService;
    private readonly AdresaService _adresaService;
    private readonly IzdavacService _izdavacService;
    private readonly AutorDao _autorDao;

    public AutorController(AutorService autorService, AdresaService adresaService,
        IzdavacService izdavacService, AutorDao autorDao)
    {
        _autorService = autorService;
        _adresaService = adresaService;
        _izdavacService = izdavacService;
        _autorDao = autorDao;
    }

    public List<Autor> GetAll()
    {
        return _autorService.GetAutori();
    }

    // Prazan upit vraca sve
    public List<Autor> Pretrazi(string upit)
    {
        return _autorService.PretraziAutore(upit);
    }

    public Autor Dodaj(Autor autor, Adresa adresa)
    {
        autor.AdresaId = _adresaService.DodajAdresu(adresa).Id;
        return _autorService.DodajAutora(autor);
    }

    // Vraca null ako je izmjena odbijena (autor je sef, a iskustvo bi palo ispod 5 godina).
    // Autor se mijenja PRIJE adrese, da se kod odbijene izmjene ne bi promijenila ni adresa.
    public Autor? Izmeni(Autor autor, Adresa adresa)
    {
        Autor? stari = _autorService.GetAutori().Find(a => a.Id == autor.Id);
        if (stari is null) return null;

        bool imaAdresu = stari.Adresa is not null;
        autor.AdresaId = imaAdresu ? stari.AdresaId : _adresaService.DodajAdresu(adresa).Id;

        Autor? izmenjen = _autorService.IzmeniAutora(autor);
        if (izmenjen is null) return null;

        if (imaAdresu)
        {
            adresa.Id = stari.AdresaId;
            _adresaService.IzmeniAdresu(adresa);
        }
        return izmenjen;
    }

    public bool Obrisi(int autorId)
    {
        return _autorService.ObrisiAutora(autorId);
    }

    // Za poruku u prozoru: ciji je sef autor (null ako nije nicij)
    public Izdavac? IzdavacKomeJeSef(int autorId)
    {
        return _izdavacService.IzdavacKomeJeSef(autorId);
    }

    public void Subscribe(IObserver observer)
    {
        _autorDao.AutorSubject.Subscribe(observer);
    }
}
