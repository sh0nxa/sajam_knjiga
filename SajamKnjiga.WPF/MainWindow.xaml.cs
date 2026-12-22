using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.WPF.DTO;
using SajamKnjiga.WPF.View;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SajamKnjiga.WPF;

// Po uzoru na MainWindow iz MVCExample (vjezbe 7)
public partial class MainWindow : Window, IObserver
{
    private readonly PosetilacController _posetilacController;
    private readonly AutorController _autorController;
    private readonly KnjigaController _knjigaController;
    private readonly IzdavacController _izdavacController;
    private readonly KupovinaController _kupovinaController;

    // Za njih su vezane tabele. ObservableCollection sama javlja tabeli kad se red doda ili obrise.
    public ObservableCollection<PosetilacDTO> Posetioci { get; } = new();
    public ObservableCollection<AutorDTO> Autori { get; } = new();
    public ObservableCollection<KnjigaDTO> Knjige { get; } = new();

    // Oznaceni redovi, trebaju za izmjenu i brisanje
    public PosetilacDTO? SelectedPosetilac { get; set; }
    public AutorDTO? SelectedAutor { get; set; }

    // Upit za svaki tab posebno: Posetioci, Autori, Knjige. Prazan upit prikazuje sve.
    private readonly string[] _upiti = { "", "", "" };
    public KnjigaDTO? SelectedKnjiga { get; set; }

    public MainWindow(PosetilacController posetilacController, AutorController autorController, KnjigaController knjigaController, IzdavacController izdavacController, KupovinaController kupovinaController)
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
        _kupovinaController = kupovinaController;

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
        foreach (Posetilac posetilac in _posetilacController.Pretrazi(_upiti[0])) Posetioci.Add(new PosetilacDTO(posetilac));

        Autori.Clear();
        foreach (Autor autor in _autorController.Pretrazi(_upiti[1])) Autori.Add(new AutorDTO(autor));

        Knjige.Clear();
        foreach (Knjiga knjiga in _knjigaController.Pretrazi(_upiti[2])) Knjige.Add(new KnjigaDTO(knjiga));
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

            IzmenaPosetioca dijalog = new IzmenaPosetioca(_posetilacController, _kupovinaController, SelectedPosetilac.Id);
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
        if (Tabovi.SelectedIndex == 0) ObrisiPosetioca();
        else if (Tabovi.SelectedIndex == 1) ObrisiAutora();
        else if (Tabovi.SelectedIndex == 2) ObrisiKnjigu();
    }

    private void ObrisiPosetioca()
    {
        if (SelectedPosetilac == null)
        {
            MessageBox.Show("Izaberite posetioca za brisanje.", "Brisanje", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string poruka = $"Da li ste sigurni da želite da obrišete posetioca {SelectedPosetilac.Ime} {SelectedPosetilac.Prezime}?\n\n" +
            "Brišu se i sve kupovine i lista želja ovog posetioca.";

        if (PotvrdiBrisanje(poruka, "Brisanje posetioca"))
        {
            _posetilacController.Obrisi(SelectedPosetilac.Id);
        }
    }

    private void ObrisiAutora()
    {
        if (SelectedAutor == null)
        {
            MessageBox.Show("Izaberite autora za brisanje.", "Brisanje", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string poruka = $"Da li ste sigurni da želite da obrišete autora {SelectedAutor.Ime} {SelectedAutor.Prezime}?\n\n" +
            "Autor se uklanja i sa svojih knjiga.";

        Izdavac? izdavac = _autorController.IzdavacKomeJeSef(SelectedAutor.Id);
        if (izdavac != null)
        {
            poruka += $"\nAutor je šef izdavača \"{izdavac.Naziv}\", koji ostaje bez šefa.";
        }

        if (PotvrdiBrisanje(poruka, "Brisanje autora"))
        {
            _autorController.Obrisi(SelectedAutor.Id);
        }
    }

    private void ObrisiKnjigu()
    {
        if (SelectedKnjiga == null)
        {
            MessageBox.Show("Izaberite knjigu za brisanje.", "Brisanje", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // Kupovina ne moze da postoji bez knjige, zato se takva knjiga ne brise
        if (_knjigaController.ImaKupovine(SelectedKnjiga.Id))
        {
            MessageBox.Show($"Knjiga \"{SelectedKnjiga.Naziv}\" ima kupovine i ne može se obrisati.",
                "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string poruka = $"Da li ste sigurni da želite da obrišete knjigu \"{SelectedKnjiga.Naziv}\"?\n\n" +
            "Knjiga se uklanja i sa lista želja.";

        if (PotvrdiBrisanje(poruka, "Brisanje knjige"))
        {
            _knjigaController.Obrisi(SelectedKnjiga.Id);
        }
    }

    // MessageBox sa Yes/No kao na vjezbama 8. Vraca true samo ako je korisnik kliknuo Yes.
    private bool PotvrdiBrisanje(string poruka, string naslov)
    {
        MessageBoxResult odgovor = MessageBox.Show(poruka, naslov, MessageBoxButton.YesNo, MessageBoxImage.Warning);
        return odgovor == MessageBoxResult.Yes;
    }

    // Pretrazuje samo tabelu otvorenog taba , ostale dvije zadrzavaju svoj upit
    private void Pretrazi_Click(object sender, RoutedEventArgs e)
    {
        _upiti[Tabovi.SelectedIndex] = PoljePretrage.Text;
        Update();
    }

    // Kad se promijeni tab, u polju se prikaze upit tog taba.
    // Isti dogadjaj stize i kad se oznaci red u tabeli, zato se provjerava Source.
    private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source == Tabovi) PoljePretrage.Text = _upiti[Tabovi.SelectedIndex];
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
        Izdavaci prozor = new Izdavaci(_izdavacController);
        prozor.Owner = this;
        prozor.ShowDialog();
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