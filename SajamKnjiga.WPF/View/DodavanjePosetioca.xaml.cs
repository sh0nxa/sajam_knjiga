using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

// Po uzoru na AddVehicle iz MVCExample (vjezbe 7)
public partial class DodavanjePosetioca : Window
{
    private readonly PosetilacController _posetilacController;

    public PosetilacDTO Posetilac { get; set; } = new PosetilacDTO();

    public DodavanjePosetioca(PosetilacController posetilacController)
    {
        InitializeComponent();
        DataContext = this;
        _posetilacController = posetilacController;
    }

    // Dugme je onemoguceno dok svi podaci nisu ispravni, pa ovdje ne treba nova provjera
    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        _posetilacController.Dodaj(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}