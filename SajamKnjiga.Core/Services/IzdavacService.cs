using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services;

// Izdavaci i pravilo za sefa izdavaca.
public class IzdavacService
{
    public const int MinGodinaIskustvaZaSefa = 5;

    private readonly IzdavacDao _izdavacDao;
    private readonly AutorDao _autorDao;
    private readonly KnjigaDao _knjigaDao;
    private readonly PoveziReferenceService _povezivanje;

    public IzdavacService(IzdavacDao izdavacDao, AutorDao autorDao, KnjigaDao knjigaDao,
        PoveziReferenceService povezivanje)
    {
        _izdavacDao = izdavacDao;
        _autorDao = autorDao;
        _knjigaDao = knjigaDao;
        _povezivanje = povezivanje;
    }

    public List<Izdavac> GetIzdavaci() { return _izdavacDao.GetAll(); }

    // Sef izdavaca mora biti postojeci autor sa najmanje 5 godina iskustva
    public bool MozeBitiSef(int autorId)
    {
        Autor? autor = _autorDao.GetById(autorId);
        return autor is not null && autor.GodineIskustva >= MinGodinaIskustvaZaSefa;
    }

    // Vraca izdavaca kome je autor sef, ili null ako nije sef nikome
    public Izdavac? IzdavacKomeJeSef(int autorId)
    {
        return _izdavacDao.GetAll().Find(i => i.SefId == autorId);
    }

    public Izdavac? DodajIzdavaca(Izdavac izdavac)
    {
        if (izdavac.SefId is not null && !MozeBitiSef(izdavac.SefId.Value)) return null;

        Izdavac novi = _izdavacDao.Add(izdavac);
        _povezivanje.PoveziReference();
        return novi;
    }

    public Izdavac? IzmeniIzdavaca(Izdavac izdavac)
    {
        if (izdavac.SefId is not null && !MozeBitiSef(izdavac.SefId.Value)) return null;

        Izdavac? izmenjen = _izdavacDao.Update(izdavac);
        _povezivanje.PoveziReference();
        return izmenjen;
    }

    // Kada se autor obrise, izdavaci kojima je bio sef ostaju bez sefa
    public void UkloniSefa(int autorId)
    {
        foreach (Izdavac i in _izdavacDao.GetAll())
        {
            if (i.SefId == autorId)
            {
                i.SefId = null;
                _izdavacDao.Update(i);
            }
        }
        _povezivanje.PoveziReference();
    }

    // Brise izdavaca; njegove knjige ostaju bez izdavaca
    public bool ObrisiIzdavaca(int izdavacId)
    {
        Izdavac? izdavac = _izdavacDao.Remove(izdavacId);
        if (izdavac is null) return false;

        foreach (Knjiga k in _knjigaDao.GetAll())
        {
            if (k.IzdavacId == izdavacId)
            {
                k.IzdavacId = null;
                _knjigaDao.Update(k);
            }
        }

        _povezivanje.PoveziReference();
        return true;
    }
}
