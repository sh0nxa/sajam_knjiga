using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controllers;

public class KupovinaController
{
    private readonly KupovinaService _kupovinaService;
    private readonly KupovinaDao _kupovinaDao;

    public KupovinaController(KupovinaService kupovinaService, KupovinaDao kupovinaDao)
    {
        _kupovinaService = kupovinaService;
        _kupovinaDao = kupovinaDao;
    }

    public bool Ponisti(int kupovinaId)
    {
        return _kupovinaService.PonistiKupovinu(kupovinaId);
    }

    public void Subscribe(IObserver observer)
    {
        _kupovinaDao.KupovinaSubject.Subscribe(observer);
    }

    // Dijalog se odjavljuje kad se zatvori, inace bi i dalje dobijao obavjestenja
    public void Unsubscribe(IObserver observer)
    {
        _kupovinaDao.KupovinaSubject.Unsubscribe(observer);
    }
}