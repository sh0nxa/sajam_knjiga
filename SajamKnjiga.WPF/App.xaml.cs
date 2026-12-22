using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.WPF;

public partial class App : Application
{
    // Isto kao Program.cs u konzoli: sve se pravi jednom, pa se proslijedi glavnom prozoru
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        AdresaDao adresaDao = new AdresaDao();
        PosetilacDao posetilacDao = new PosetilacDao();
        AutorDao autorDao = new AutorDao();
        IzdavacDao izdavacDao = new IzdavacDao();
        KnjigaDao knjigaDao = new KnjigaDao();
        KupovinaDao kupovinaDao = new KupovinaDao();
        KnjigaAutorDao knjigaAutorDao = new KnjigaAutorDao();
        ListaZeljaDao listaZeljaDao = new ListaZeljaDao();

        PoveziReferenceService povezivanje = new PoveziReferenceService(adresaDao, posetilacDao, autorDao,
            izdavacDao, knjigaDao, kupovinaDao, knjigaAutorDao, listaZeljaDao);

        AdresaService adresaService = new AdresaService(adresaDao, posetilacDao, autorDao, povezivanje);
        PosetilacService posetilacService = new PosetilacService(posetilacDao, knjigaDao, kupovinaDao,
            listaZeljaDao, adresaService, povezivanje);
        IzdavacService izdavacService = new IzdavacService(izdavacDao, autorDao, knjigaDao, povezivanje);
        AutorService autorService = new AutorService(autorDao, knjigaAutorDao, adresaService, izdavacService, povezivanje);
        KnjigaService knjigaService = new KnjigaService(knjigaDao, autorDao, kupovinaDao, knjigaAutorDao,
            listaZeljaDao, povezivanje);
        KupovinaService kupovinaService = new KupovinaService(kupovinaDao, posetilacDao, knjigaDao,
    listaZeljaDao, povezivanje);

        PosetilacController posetilacController = new PosetilacController(posetilacService, adresaService, posetilacDao);
        AutorController autorController = new AutorController(autorService, adresaService, izdavacService, autorDao);
        KnjigaController knjigaController = new KnjigaController(knjigaService, knjigaDao);
        IzdavacController izdavacController = new IzdavacController(izdavacService, izdavacDao);
        KupovinaController kupovinaController = new KupovinaController(kupovinaService, kupovinaDao);

        MainWindow mainWindow = new MainWindow(posetilacController, autorController, knjigaController,
    izdavacController, kupovinaController);
        mainWindow.Show();
    }
}