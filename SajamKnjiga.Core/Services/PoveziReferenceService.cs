using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services;

// Od ID-jeva iz fajlova pravi reference i liste u memoriji (npr. knjiga.Izdavac, posetilac.Kupovine).
// Poziva se pri pokretanju i posle svake izmjene (zovu ga ostali servisi).
public class PoveziReferenceService
{
    private readonly AdresaDao _adresaDao;
    private readonly PosetilacDao _posetilacDao;
    private readonly AutorDao _autorDao;
    private readonly IzdavacDao _izdavacDao;
    private readonly KnjigaDao _knjigaDao;
    private readonly KupovinaDao _kupovinaDao;
    private readonly KnjigaAutorDao _knjigaAutorDao;
    private readonly ListaZeljaDao _listaZeljaDao;

    public PoveziReferenceService(AdresaDao adresaDao, PosetilacDao posetilacDao, AutorDao autorDao,
        IzdavacDao izdavacDao, KnjigaDao knjigaDao, KupovinaDao kupovinaDao,
        KnjigaAutorDao knjigaAutorDao, ListaZeljaDao listaZeljaDao)
    {
        _adresaDao = adresaDao;
        _posetilacDao = posetilacDao;
        _autorDao = autorDao;
        _izdavacDao = izdavacDao;
        _knjigaDao = knjigaDao;
        _kupovinaDao = kupovinaDao;
        _knjigaAutorDao = knjigaAutorDao;
        _listaZeljaDao = listaZeljaDao;

        PoveziReference();
    }

    // liste se prvo prazne da ne bi bilo duplikata
    public void PoveziReference()
    {
        foreach (Posetilac p in _posetilacDao.GetAll())
        {
            p.Adresa = _adresaDao.GetById(p.AdresaId);
            p.Kupovine.Clear();
            p.ListaZelja.Clear();
        }

        foreach (Autor a in _autorDao.GetAll())
        {
            a.Adresa = _adresaDao.GetById(a.AdresaId);
            a.Knjige.Clear();
        }

        foreach (Izdavac i in _izdavacDao.GetAll())
        {
            i.Sef = i.SefId is null ? null : _autorDao.GetById(i.SefId.Value);
            i.Knjige.Clear();
        }

        foreach (Knjiga k in _knjigaDao.GetAll())
        {
            k.Izdavac = k.IzdavacId is null ? null : _izdavacDao.GetById(k.IzdavacId.Value);
            k.Izdavac?.Knjige.Add(k);
            k.Autori.Clear();
            k.ZeljeliPosetioci.Clear();
            k.Kupovine.Clear();
        }

        foreach (KnjigaAutor veza in _knjigaAutorDao.GetAll())
        {
            Knjiga? k = _knjigaDao.GetById(veza.KnjigaId);
            Autor? a = _autorDao.GetById(veza.AutorId);
            if (k is null || a is null) continue;

            k.Autori.Add(a);
            a.Knjige.Add(k);
        }

        foreach (ListaZeljaStavka stavka in _listaZeljaDao.GetAll())
        {
            Posetilac? p = _posetilacDao.GetById(stavka.PosetilacId);
            Knjiga? k = _knjigaDao.GetById(stavka.KnjigaId);
            if (p is null || k is null) continue;

            p.ListaZelja.Add(k);
            k.ZeljeliPosetioci.Add(p);
        }

        foreach (Kupovina kupovina in _kupovinaDao.GetAll())
        {
            kupovina.Posetilac = _posetilacDao.GetById(kupovina.PosetilacId);
            kupovina.Knjiga = _knjigaDao.GetById(kupovina.KnjigaId);
            kupovina.Posetilac?.Kupovine.Add(kupovina);
            kupovina.Knjiga?.Kupovine.Add(kupovina);
        }

        ObavijestiPosmatrace();
    }

    // Observer: tek sada su podaci i reference spremni, pa javljamo svim posmatracima (npr. tabelama u WPF-u).
    // Obavjestavaju se svi, jer jedna izmjena moze uticati na vise entiteta (npr. brisanje autora mijenja i izdavaca).
    private void ObavijestiPosmatrace()
    {
        _adresaDao.AdresaSubject.NotifyObservers();
        _posetilacDao.PosetilacSubject.NotifyObservers();
        _autorDao.AutorSubject.NotifyObservers();
        _izdavacDao.IzdavacSubject.NotifyObservers();
        _knjigaDao.KnjigaSubject.NotifyObservers();
        _kupovinaDao.KupovinaSubject.NotifyObservers();
    }
}
