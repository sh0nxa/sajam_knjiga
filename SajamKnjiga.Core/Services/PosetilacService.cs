using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services;

// Posjetioci i njihove liste zelja.
public class PosetilacService
{
    private readonly PosetilacDao _posetilacDao;
    private readonly KnjigaDao _knjigaDao;
    private readonly KupovinaDao _kupovinaDao;
    private readonly ListaZeljaDao _listaZeljaDao;
    private readonly AdresaService _adresaService;
    private readonly PoveziReferenceService _povezivanje;

    public PosetilacService(PosetilacDao posetilacDao, KnjigaDao knjigaDao, KupovinaDao kupovinaDao,
        ListaZeljaDao listaZeljaDao, AdresaService adresaService, PoveziReferenceService povezivanje)
    {
        _posetilacDao = posetilacDao;
        _knjigaDao = knjigaDao;
        _kupovinaDao = kupovinaDao;
        _listaZeljaDao = listaZeljaDao;
        _adresaService = adresaService;
        _povezivanje = povezivanje;
    }

    public List<Posetilac> GetPosetioci() { return _posetilacDao.GetAll(); }

    public Posetilac DodajPosetioca(Posetilac posetilac)
    {
        Posetilac novi = _posetilacDao.Add(posetilac);
        _povezivanje.PoveziReference();
        return novi;
    }

    public Posetilac? IzmeniPosetioca(Posetilac posetilac)
    {
        Posetilac? izmenjen = _posetilacDao.Update(posetilac);
        _povezivanje.PoveziReference();
        return izmenjen;
    }

    // Brise posjetioca, njegove kupovine, listu zelja i adresu (ako je niko drugi ne koristi)
    public bool ObrisiPosetioca(int posetilacId)
    {
        Posetilac? posetilac = _posetilacDao.Remove(posetilacId);
        if (posetilac is null) return false;

        foreach (Kupovina k in posetilac.Kupovine)
        {
            _kupovinaDao.Remove(k.Id);
        }
        _listaZeljaDao.RemoveByPosetilac(posetilacId);
        // ObrisiAdresu sama provjerava da li adresu jos neko koristi
        _adresaService.ObrisiAdresu(posetilac.AdresaId);

        _povezivanje.PoveziReference();
        return true;
    }

    // ---------- Lista zelja ----------

    public bool DodajNaListuZelja(int posetilacId, int knjigaId)
    {
        if (_posetilacDao.GetById(posetilacId) is null || _knjigaDao.GetById(knjigaId) is null) return false;

        bool dodato = _listaZeljaDao.Add(posetilacId, knjigaId);
        _povezivanje.PoveziReference();
        return dodato;
    }

    public bool UkloniSaListeZelja(int posetilacId, int knjigaId)
    {
        bool uklonjeno = _listaZeljaDao.Remove(posetilacId, knjigaId);
        _povezivanje.PoveziReference();
        return uklonjeno;
    }
}
