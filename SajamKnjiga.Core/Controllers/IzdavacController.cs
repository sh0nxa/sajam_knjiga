using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controllers;

// Po uzoru na VehiclesController iz MVCExample (vjezbe 7).
public class IzdavacController
{
    private readonly IzdavacService _izdavacService;
    private readonly IzdavacDao _izdavacDao;

    public IzdavacController(IzdavacService izdavacService, IzdavacDao izdavacDao)
    {
        _izdavacService = izdavacService;
        _izdavacDao = izdavacDao;
    }

    public List<Izdavac> GetAll()
    {
        return _izdavacService.GetIzdavaci();
    }

    // Za izbor sefa u prozoru: samo autori sa bar 5 godina iskustva
    public bool MozeBitiSef(int autorId)
    {
        return _izdavacService.MozeBitiSef(autorId);
    }

    // Vraca null ako sef ne ispunjava uslov
    public Izdavac? Dodaj(Izdavac izdavac)
    {
        return _izdavacService.DodajIzdavaca(izdavac);
    }

    public Izdavac? Izmeni(Izdavac izdavac)
    {
        return _izdavacService.IzmeniIzdavaca(izdavac);
    }

    public bool Obrisi(int izdavacId)
    {
        return _izdavacService.ObrisiIzdavaca(izdavacId);
    }

    public void Subscribe(IObserver observer)
    {
        _izdavacDao.IzdavacSubject.Subscribe(observer);
    }
}
