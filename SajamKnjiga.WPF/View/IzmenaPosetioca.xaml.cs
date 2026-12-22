using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

public partial class IzmenaPosetioca : Window, IObserver
{
    private readonly PosetilacController _posetilacController;
    private readonly KupovinaController _kupovinaController;
    private readonly int _posetilacId;

    public PosetilacDTO Posetilac { get; set; }

    // Tab Kupljene
    public ObservableCollection<KupovinaDTO> Kupovine { get; } = new();
    public KupovinaDTO? SelectedKupovina { get; set; }

    public IzmenaPosetioca(PosetilacController posetilacController, KupovinaController kupovinaController, int posetilacId)
    {
        InitializeComponent();
        _posetilacController = posetilacController;
        _kupovinaController = kupovinaController;
        _posetilacId = posetilacId;

        // Pravi se novi DTO, a ne koristi onaj iz tabele. Inace bi se tabela mijenjala
        // dok korisnik kuca, pa Odustani ne bi nista ponistio.
        Posetilac = new PosetilacDTO(NadjiPosetioca());
        DataContext = this;

        _kupovinaController.Subscribe(this);
        Update();
    }

    private Posetilac NadjiPosetioca()
    {
        return _posetilacController.GetAll().First(p => p.Id == _posetilacId);
    }

    // Observer: osvjezava samo tabelu. Informacije se ne diraju, da se ne izgubi ono sto je korisnik ukucao.
    public void Update()
    {
        Posetilac posetilac = NadjiPosetioca();

        Kupovine.Clear();
        foreach (Kupovina kupovina in posetilac.Kupovine) Kupovine.Add(new KupovinaDTO(kupovina));

        ProsecnaOcena.Text = "Prosečna ocena: " + posetilac.ProsecnaOcena.ToString("F2", CultureInfo.InvariantCulture);
        Potroseno.Text = "Potrošeno: " + posetilac.UkupnoPotroseno.ToString("F2", CultureInfo.InvariantCulture) + " RSD";
    }

    protected override void OnClosed(EventArgs e)
    {
        _kupovinaController.Unsubscribe(this);
        base.OnClosed(e);
    }

    private void PonistiKupovinu_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedKupovina == null)
        {
            MessageBox.Show("Izaberite kupovinu za poništavanje.", "Poništi kupovinu", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        PotvrdaDijalog dijalog = new PotvrdaDijalog("Poništi kupovinu",
            "Da li ste sigurni\nda želite da poništite kupovinu?", "Potvrdi", "Odustani");
        dijalog.Owner = this;

        if (dijalog.ShowDialog() == true)
        {
            _kupovinaController.Ponisti(SelectedKupovina.Id);
        }
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        _posetilacController.Izmeni(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}