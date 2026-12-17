using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services;

// Knjige i njihovi autori (veza knjiga-autor).
public class KnjigaService
{
    private readonly KnjigaDao _knjigaDao;
    private readonly AutorDao _autorDao;
    private readonly KupovinaDao _kupovinaDao;
    private readonly KnjigaAutorDao _knjigaAutorDao;
    private readonly ListaZeljaDao _listaZeljaDao;
    private readonly PoveziReferenceService _povezivanje;

    public KnjigaService(KnjigaDao knjigaDao, AutorDao autorDao, KupovinaDao kupovinaDao,
        KnjigaAutorDao knjigaAutorDao, ListaZeljaDao listaZeljaDao, PoveziReferenceService povezivanje)
    {
        _knjigaDao = knjigaDao;
        _autorDao = autorDao;
        _kupovinaDao = kupovinaDao;
        _knjigaAutorDao = knjigaAutorDao;
        _listaZeljaDao = listaZeljaDao;
        _povezivanje = povezivanje;
    }

    public List<Knjiga> GetKnjige() { return _knjigaDao.GetAll(); }
    
    // Dio naziva ili dio ISBN-a. Upit se ne dijeli po zarezu, jer i naziv moze da ima zarez.
    public List<Knjiga> PretraziKnjige(string upit)
    {
        string tekst = upit.Trim();
        return _knjigaDao.GetAll().FindAll(k => Pretraga.Sadrzi(k.Naziv, tekst) || Pretraga.Sadrzi(k.Isbn, tekst));
    }

    public Knjiga DodajKnjigu(Knjiga knjiga)
    {
        Knjiga nova = _knjigaDao.Add(knjiga);
        _povezivanje.PoveziReference();
        return nova;
    }

    public Knjiga? IzmeniKnjigu(Knjiga knjiga)
    {
        Knjiga? izmenjena = _knjigaDao.Update(knjiga);
        _povezivanje.PoveziReference();
        return izmenjena;
    }

    public bool DodajAutoraKnjizi(int knjigaId, int autorId)
    {
        if (_knjigaDao.GetById(knjigaId) is null || _autorDao.GetById(autorId) is null) return false;

        bool dodato = _knjigaAutorDao.Add(knjigaId, autorId);
        _povezivanje.PoveziReference();
        return dodato;
    }

    public bool UkloniAutoraSaKnjige(int knjigaId, int autorId)
    {
        bool uklonjeno = _knjigaAutorDao.Remove(knjigaId, autorId);
        _povezivanje.PoveziReference();
        return uklonjeno;
    }

    public bool KnjigaImaKupovine(int knjigaId)
    {
        return _kupovinaDao.GetAll().Exists(k => k.KnjigaId == knjigaId);
    }

    // Knjiga sa kupovinama se ne moze obrisati. Inace se brisu i njene veze sa autorima i listom zelja.
    public bool ObrisiKnjigu(int knjigaId)
    {
        if (KnjigaImaKupovine(knjigaId)) return false;

        Knjiga? knjiga = _knjigaDao.Remove(knjigaId);
        if (knjiga is null) return false;

        _knjigaAutorDao.RemoveByKnjiga(knjigaId);
        _listaZeljaDao.RemoveByKnjiga(knjigaId);

        _povezivanje.PoveziReference();
        return true;
    }
}
