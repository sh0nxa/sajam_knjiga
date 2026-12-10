using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleApp.Views;

// Glavni meni koji korisnika usmjerava na menije pojedinacnih entiteta, po uzoru na CRUDExample
class MainConsoleView
{
    private readonly AdresaService _adresaService;
    private readonly PosetilacService _posetilacService;
    private readonly AutorService _autorService;
    private readonly IzdavacService _izdavacService;
    private readonly KnjigaService _knjigaService;
    private readonly KupovinaService _kupovinaService;

    public MainConsoleView(AdresaService adresaService, PosetilacService posetilacService, AutorService autorService,
        IzdavacService izdavacService, KnjigaService knjigaService, KupovinaService kupovinaService)
    {
        _adresaService = adresaService;
        _posetilacService = posetilacService;
        _autorService = autorService;
        _izdavacService = izdavacService;
        _knjigaService = knjigaService;
        _kupovinaService = kupovinaService;
    }

    public void RunMenu()
    {
        while (true)
        {
            ShowMenu();
            string userInput = Console.ReadLine() ?? "0";
            if (userInput == "0") break;
            HandleMenuInput(userInput);
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== SAJAM KNJIGA =====");
        Console.WriteLine("1: Posetioci");
        Console.WriteLine("2: Autori");
        Console.WriteLine("3: Knjige");
        Console.WriteLine("4: Izdavaci");
        Console.WriteLine("5: Kupovine");
        Console.WriteLine("6: Adrese");
        Console.WriteLine("0: Izlaz");
        Console.Write("Izaberite opciju: ");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                new PosetilacConsoleView(_posetilacService, _adresaService).RunMenu();
                break;
            case "2":
                new AutorConsoleView(_autorService, _adresaService, _izdavacService).RunMenu();
                break;
            case "3":
                new KnjigaConsoleView(_knjigaService, _autorService, _izdavacService).RunMenu();
                break;
            case "4":
                new IzdavacConsoleView(_izdavacService, _autorService).RunMenu();
                break;
            case "5":
                new KupovinaConsoleView(_kupovinaService, _posetilacService, _knjigaService).RunMenu();
                break;
            case "6":
                new AdresaConsoleView(_adresaService, _posetilacService, _autorService).RunMenu();
                break;
            default:
                Console.WriteLine("Nepostojeca opcija.");
                break;
        }
    }
}