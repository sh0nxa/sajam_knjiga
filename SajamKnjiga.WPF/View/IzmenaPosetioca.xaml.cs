using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

public partial class IzmenaPosetioca : Window
{
    private readonly PosetilacController _posetilacController;

    public PosetilacDTO Posetilac { get; set; }

    public IzmenaPosetioca(PosetilacController posetilacController, int posetilacId)
    {
        InitializeComponent();
        _posetilacController = posetilacController;

        // Pravi se novi DTO, a ne koristi onaj iz tabele. Inace bi se tabela mijenjala
        // dok korisnik kuca, pa Odustani ne bi nista ponistio.
        Posetilac = new PosetilacDTO(_posetilacController.GetAll().First(p => p.Id == posetilacId));
        DataContext = this;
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