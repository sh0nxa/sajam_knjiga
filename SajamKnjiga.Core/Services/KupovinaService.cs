using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services;

// Kupovine. Kupovina mora imati postojeceg posjetioca i postojecu knjigu.
public class KupovinaService
{
    private readonly KupovinaDao _kupovinaDao;
    private readonly PosetilacDao _posetilacDao;
    private readonly KnjigaDao _knjigaDao;
    private readonly PoveziReferenceService _povezivanje;

    public KupovinaService(KupovinaDao kupovinaDao, PosetilacDao posetilacDao, KnjigaDao knjigaDao,
        PoveziReferenceService povezivanje)
    {
        _kupovinaDao = kupovinaDao;
        _posetilacDao = posetilacDao;
        _knjigaDao = knjigaDao;
        _povezivanje = povezivanje;
    }

    public List<Kupovina> GetKupovine() { return _kupovinaDao.GetAll(); }

    public Kupovina? DodajKupovinu(Kupovina kupovina)
    {
        if (_posetilacDao.GetById(kupovina.PosetilacId) is null || _knjigaDao.GetById(kupovina.KnjigaId) is null) return null;

        Kupovina nova = _kupovinaDao.Add(kupovina);
        _povezivanje.PoveziReference();
        return nova;
    }

    public Kupovina? IzmeniKupovinu(Kupovina kupovina)
    {
        Kupovina? izmenjena = _kupovinaDao.Update(kupovina);
        _povezivanje.PoveziReference();
        return izmenjena;
    }

    public bool ObrisiKupovinu(int kupovinaId)
    {
        bool obrisana = _kupovinaDao.Remove(kupovinaId) is not null;
        _povezivanje.PoveziReference();
        return obrisana;
    }
}
