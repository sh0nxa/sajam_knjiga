using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.WPF.DTO;
using SajamKnjiga.WPF.View;

namespace SajamKnjiga.WPF;

// Po uzoru na MainWindow iz MVCExample (vjezbe 7)
public partial class MainWindow : Window, IObserver
{
    private readonly PosetilacController _posetilacController;
    private readonly AutorController _autorController;
    private readonly KnjigaController _knjigaController;
    private readonly IzdavacController _izdavacController;

    // Za njih su vezane tabele. ObservableCollection sama javlja tabeli kad se red doda ili obrise.
    public ObservableCollection<PosetilacDTO> Posetioci { get; } = new();
    public ObservableCollection<AutorDTO> Autori { get; } = new();
    public ObservableCollection<KnjigaDTO> Knjige { get; } = new();

    // Oznaceni redovi, trebaju za izmjenu i brisanje
    public PosetilacDTO? SelectedPosetilac { get; set; }
    public AutorDTO? SelectedAutor { get; set; }
    public KnjigaDTO? SelectedKnjiga { get; set; }

    public MainWindow(PosetilacController posetilacController, AutorController autorController, KnjigaController knjigaController, IzdavacController izdavacController)
    {
        InitializeComponent();
        DataContext = this;

        // 3/4 ekrana, a centriran je preko WindowStartupLocation u XAML-u
        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        _posetilacController = posetilacController;
        _autorController = autorController;
        _knjigaController = knjigaController;
        _izdavacController = izdavacController; 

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

    // Isti metod koriste stavka menija File > New i prvo dugme u toolbaru
    private void Dodaj_Click(object sender, RoutedEventArgs e)
    {
        if (Tabovi.SelectedIndex == 0)
        {
            DodavanjePosetioca dijalog = new DodavanjePosetioca(_posetilacController);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
        else if (Tabovi.SelectedIndex == 1)
        {
            DodavanjeAutora dijalog = new DodavanjeAutora(_autorController);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
        else if (Tabovi.SelectedIndex == 2)
        {
            DodavanjeKnjige dijalog = new DodavanjeKnjige(_knjigaController, _autorController, _izdavacController);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
    }
    private void Izmeni_Click(object sender, RoutedEventArgs e)
    {
        if (Tabovi.SelectedIndex == 0)
        {
            if (SelectedPosetilac == null)
            {
                MessageBox.Show("Izaberite posetioca za izmenu.", "Izmena", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            IzmenaPosetioca dijalog = new IzmenaPosetioca(_posetilacController, SelectedPosetilac.Id);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
        else if (Tabovi.SelectedIndex == 1)
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show("Izaberite autora za izmenu.", "Izmena", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            IzmenaAutora dijalog = new IzmenaAutora(_autorController, SelectedAutor.Id);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
        else if (Tabovi.SelectedIndex == 2)
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show("Izaberite knjigu za izmenu.", "Izmena", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            IzmenaKnjige dijalog = new IzmenaKnjige(_knjigaController, _autorController, _izdavacController,
                SelectedKnjiga.Id);
            dijalog.Owner = this;
            dijalog.ShowDialog();
        }
    }

    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
    }

    private void Pretrazi_Click(object sender, RoutedEventArgs e)
    {
    }

    // DAO upisuje u CSV posle svake izmjene, pa ovdje nema sta dodatno da se snimi

    private void Sacuvaj_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Svi podaci su sačuvani. Aplikacija ih čuva automatski posle svake izmene.",
            "Save", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OtvoriPosetioce_Click(object sender, RoutedEventArgs e)
    {
        Tabovi.SelectedIndex = 0;
    }

    private void OtvoriAutore_Click(object sender, RoutedEventArgs e)
    {
        Tabovi.SelectedIndex = 1;
    }

    private void OtvoriKnjige_Click(object sender, RoutedEventArgs e)
    {
        Tabovi.SelectedIndex = 2;
    }

    private void OtvoriIzdavace_Click(object sender, RoutedEventArgs e)
    {
    }

    private void Zatvori_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OAplikaciji_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Sajam knjiga, verzija 1.0\n\n" +
            "Aplikacija za referenta sajma knjiga. Vodi evidenciju o posetiocima, autorima, " +
            "knjigama, izdavačima i kupovinama.\n\n" +
            "Autor: Djordje Gušić\n" +
            "Rođen 2004. godine u Nevesinju. Student 3. godine na FTN, smjer E2.",
            "About", MessageBoxButton.OK, MessageBoxImage.Information);
    }


}