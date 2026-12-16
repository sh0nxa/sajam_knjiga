using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF;

// Po uzoru na MainWindow iz MVCExample (vjezbe 7)
public partial class MainWindow : Window, IObserver
{
    private readonly PosetilacController _posetilacController;
    private readonly AutorController _autorController;
    private readonly KnjigaController _knjigaController;

    // Za njih su vezane tabele. ObservableCollection sama javlja tabeli kad se red doda ili obrise.
    public ObservableCollection<PosetilacDTO> Posetioci { get; } = new();
    public ObservableCollection<AutorDTO> Autori { get; } = new();
    public ObservableCollection<KnjigaDTO> Knjige { get; } = new();

    // Oznaceni redovi, trebaju za izmjenu i brisanje
    public PosetilacDTO? SelectedPosetilac { get; set; }
    public AutorDTO? SelectedAutor { get; set; }
    public KnjigaDTO? SelectedKnjiga { get; set; }

    public MainWindow(PosetilacController posetilacController, AutorController autorController,
        KnjigaController knjigaController)
    {
        InitializeComponent();
        DataContext = this;

        // 3/4 ekrana, a centriran je preko WindowStartupLocation u XAML-u
        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        _posetilacController = posetilacController;
        _autorController = autorController;
        _knjigaController = knjigaController;

        _posetilacController.Subscribe(this);
        _autorController.Subscribe(this);
        _knjigaController.Subscribe(this);

        Update();
        PokreniSat();
    }

    // Observer: poziva se posle svake izmjene podataka, pa se tabele ponovo napune
    public void Update()
    {
        Posetioci.Clear();
        foreach (Posetilac posetilac in _posetilacController.GetAll()) Posetioci.Add(new PosetilacDTO(posetilac));

        Autori.Clear();
        foreach (Autor autor in _autorController.GetAll()) Autori.Add(new AutorDTO(autor));

        Knjige.Clear();
        foreach (Knjiga knjiga in _knjigaController.GetAll()) Knjige.Add(new KnjigaDTO(knjiga));
    }

    // Datum i vrijeme u status baru, osvjezava se svake sekunde
    private void PokreniSat()
    {
        PrikaziVreme();

        DispatcherTimer tajmer = new DispatcherTimer();
        tajmer.Interval = TimeSpan.FromSeconds(1);
        tajmer.Tick += (sender, e) => PrikaziVreme();
        tajmer.Start();
    }

    private void PrikaziVreme()
    {
        DatumVreme.Text = DateTime.Now.ToString("dd.MM.yyyy.  HH:mm:ss");
    }
}