// Po uzoru na Program iz CRUDExample (vjezbe 3)
using System.Text;
using SajamKnjiga.ConsoleApp.Views;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Services;

// Da bi se slova č, ć, š, ž, đ ispravno prikazivala i unosila
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Svaki DAO se pravi samo jednom, da bi svi servisi radili sa istim listama u memoriji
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

MainConsoleView mainView = new MainConsoleView(adresaService, posetilacService, autorService,
    izdavacService, knjigaService, kupovinaService);
mainView.RunMenu();