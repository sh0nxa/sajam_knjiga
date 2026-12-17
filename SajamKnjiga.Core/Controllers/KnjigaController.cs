using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controllers;

// Po uzoru na VehiclesController iz MVCExample (vjezbe 7).
public class KnjigaController
{
    private readonly KnjigaService _knjigaService;
    private readonly KnjigaDao _knjigaDao;

    public KnjigaController(KnjigaService knjigaService, KnjigaDao knjigaDao)
    {
        _knjigaService = knjigaService;
        _knjigaDao = knjigaDao;
    }

    public List<Knjiga> GetAll()
    {
        return _knjigaService.GetKnjige();
    }

    // Prazan upit vraca sve
    public List<Knjiga> Pretrazi(string upit)
    {
        return _knjigaService.PretraziKnjige(upit);
    }

    // Knjiga se prvo snimi (da dobije ID), pa joj se dodaju autori
    public Knjiga Dodaj(Knjiga knjiga, List<int> autorIds)
    {
        Knjiga nova = _knjigaService.DodajKnjigu(knjiga);
        foreach (int autorId in autorIds)
        {
            _knjigaService.DodajAutoraKnjizi(nova.Id, autorId);
        }
        return nova;
    }

    // Isto kao u konzoli: uklone se autori kojih vise nema, dodaju se novi
    public Knjiga? Izmeni(Knjiga knjiga, List<int> autorIds)
    {
        Knjiga? stara = _knjigaService.GetKnjige().Find(k => k.Id == knjiga.Id);
        if (stara is null) return null;

        List<int> stariAutori = stara.Autori.Select(a => a.Id).ToList();

        Knjiga? izmenjena = _knjigaService.IzmeniKnjigu(knjiga);
        if (izmenjena is null) return null;

        foreach (int autorId in stariAutori.Except(autorIds))
        {
            _knjigaService.UkloniAutoraSaKnjige(knjiga.Id, autorId);
        }
        foreach (int autorId in autorIds.Except(stariAutori))
        {
            _knjigaService.DodajAutoraKnjizi(knjiga.Id, autorId);
        }
        return izmenjena;
    }

    // Za poruku u prozoru: knjiga sa kupovinama se ne moze obrisati
    public bool ImaKupovine(int knjigaId)
    {
        return _knjigaService.KnjigaImaKupovine(knjigaId);
    }

    public bool Obrisi(int knjigaId)
    {
        return _knjigaService.ObrisiKnjigu(knjigaId);
    }

    public void Subscribe(IObserver observer)
    {
        _knjigaDao.KnjigaSubject.Subscribe(observer);
    }
}
