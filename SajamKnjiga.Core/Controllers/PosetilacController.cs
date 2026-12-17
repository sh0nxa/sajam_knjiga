using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controllers;

// Po uzoru na VehiclesController iz MVCExample (vjezbe 7).
// Tanak sloj izmedju prozora (View) i servisa: ne sadrzi pravila, samo prosljedjuje pozive.
public class PosetilacController
{
    private readonly PosetilacService _posetilacService;
    private readonly AdresaService _adresaService;
    private readonly PosetilacDao _posetilacDao;

    public PosetilacController(PosetilacService posetilacService, AdresaService adresaService, PosetilacDao posetilacDao)
    {
        _posetilacService = posetilacService;
        _adresaService = adresaService;
        _posetilacDao = posetilacDao;
    }

    public List<Posetilac> GetAll()
    {
        return _posetilacService.GetPosetioci();
    }

    // Prazan upit vraca sve
    public List<Posetilac> Pretrazi(string upit)
    {
        return _posetilacService.PretraziPosetioce(upit);
    }

    // U dijalogu se posjetilac i adresa unose zajedno: prvo se snimi adresa, pa posjetilac dobije njen ID
    public Posetilac Dodaj(Posetilac posetilac, Adresa adresa)
    {
        posetilac.AdresaId = _adresaService.DodajAdresu(adresa).Id;
        return _posetilacService.DodajPosetioca(posetilac);
    }

    // Isto kao u konzoli: postojeca adresa se mijenja, a ako je nema, pravi se nova
    public Posetilac? Izmeni(Posetilac posetilac, Adresa adresa)
    {
        Posetilac? stari = _posetilacService.GetPosetioci().Find(p => p.Id == posetilac.Id);
        if (stari is null) return null;

        if (stari.Adresa is null)
        {
            posetilac.AdresaId = _adresaService.DodajAdresu(adresa).Id;
        }
        else
        {
            adresa.Id = stari.AdresaId;
            _adresaService.IzmeniAdresu(adresa);
            posetilac.AdresaId = stari.AdresaId;
        }

        return _posetilacService.IzmeniPosetioca(posetilac);
    }

    public bool Obrisi(int posetilacId)
    {
        return _posetilacService.ObrisiPosetioca(posetilacId);
    }

    // Prozor (IObserver) se prijavljuje da bude obavijesten kada se posjetioci promijene
    public void Subscribe(IObserver observer)
    {
        _posetilacDao.PosetilacSubject.Subscribe(observer);
    }
}
