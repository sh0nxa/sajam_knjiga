using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services;

// Adrese posjetilaca i autora. Adresa se ne moze obrisati dok je neko koristi.
public class AdresaService
{
    private readonly AdresaDao _adresaDao;
    private readonly PosetilacDao _posetilacDao;
    private readonly AutorDao _autorDao;
    private readonly PoveziReferenceService _povezivanje;

    public AdresaService(AdresaDao adresaDao, PosetilacDao posetilacDao, AutorDao autorDao,
        PoveziReferenceService povezivanje)
    {
        _adresaDao = adresaDao;
        _posetilacDao = posetilacDao;
        _autorDao = autorDao;
        _povezivanje = povezivanje;
    }

    public List<Adresa> GetAdrese() { return _adresaDao.GetAll(); }

    public Adresa DodajAdresu(Adresa adresa)
    {
        Adresa nova = _adresaDao.Add(adresa);
        _povezivanje.PoveziReference();
        return nova;
    }

    public Adresa? IzmeniAdresu(Adresa adresa)
    {
        Adresa? izmenjena = _adresaDao.Update(adresa);
        _povezivanje.PoveziReference();
        return izmenjena;
    }

    public bool AdresaSeKoristi(int adresaId)
    {
        return _posetilacDao.GetAll().Exists(p => p.AdresaId == adresaId)
            || _autorDao.GetAll().Exists(a => a.AdresaId == adresaId);
    }

    // Adresa se ne moze obrisati dok je koristi neki posjetilac ili autor
    public bool ObrisiAdresu(int adresaId)
    {
        if (AdresaSeKoristi(adresaId)) return false;

        bool obrisana = _adresaDao.Remove(adresaId) is not null;
        _povezivanje.PoveziReference();
        return obrisana;
    }
}
