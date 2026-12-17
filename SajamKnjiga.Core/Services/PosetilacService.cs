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

    // Jedna rijec: prezime. Dve rijeci: prezime, ime. Tri rijeci: broj karte, ime, prezime.
    public List<Posetilac> PretraziPosetioce(string upit)
    {
        List<Posetilac> posetioci = _posetilacDao.GetAll();
        if (string.IsNullOrWhiteSpace(upit)) return posetioci;

        string[] reci = Pretraga.RazdvojReci(upit);
        if (reci[0] == string.Empty) return new List<Posetilac>(); // prva rijec je obavezna

        switch (reci.Length)
        {
            case 1:
                return posetioci.FindAll(p => Pretraga.Sadrzi(p.Prezime, reci[0]));
            case 2:
                return posetioci.FindAll(p => Pretraga.Sadrzi(p.Prezime, reci[0])
                    && Pretraga.Sadrzi(p.Ime, reci[1]));
            case 3:
                return posetioci.FindAll(p => Pretraga.Sadrzi(p.BrojClanskeKarte, reci[0])
                    && Pretraga.Sadrzi(p.Ime, reci[1])
                    && Pretraga.Sadrzi(p.Prezime, reci[2]));
            default:
                return new List<Posetilac>();
        }
    }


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
