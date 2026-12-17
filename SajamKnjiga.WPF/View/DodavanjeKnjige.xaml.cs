using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

// Po uzoru na AddVehicle iz MVCExample (vjezbe 7)
public partial class DodavanjeKnjige : Window
{
    private readonly KnjigaController _knjigaController;

    public KnjigaDTO Knjiga { get; set; } = new KnjigaDTO();

    public DodavanjeKnjige(KnjigaController knjigaController, AutorController autorController,
        IzdavacController izdavacController)
    {
        InitializeComponent();
        Forma.PopuniListe(izdavacController.GetAll(), autorController.GetAll());
        DataContext = this;
        _knjigaController = knjigaController;
    }

    // Dugme je onemoguceno dok svi podaci nisu ispravni, pa ovdje ne treba nova provjera
    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        _knjigaController.Dodaj(Knjiga.ToKnjiga(), Knjiga.AutorIds);
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}