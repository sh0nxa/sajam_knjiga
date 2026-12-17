using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

// Po uzoru na AddVehicle iz MVCExample (vjezbe 7)
public partial class DodavanjeAutora : Window
{
    private readonly AutorController _autorController;

    public AutorDTO Autor { get; set; } = new AutorDTO();

    public DodavanjeAutora(AutorController autorController)
    {
        InitializeComponent();
        DataContext = this;
        _autorController = autorController;
    }

    // Dugme je onemoguceno dok svi podaci nisu ispravni, pa ovdje ne treba nova provjera
    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        _autorController.Dodaj(Autor.ToAutor(), Autor.ToAdresa());
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}