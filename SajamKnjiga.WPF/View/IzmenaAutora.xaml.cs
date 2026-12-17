using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

public partial class IzmenaAutora : Window
{
    private readonly AutorController _autorController;

    public AutorDTO Autor { get; set; }

    public IzmenaAutora(AutorController autorController, int autorId)
    {
        InitializeComponent();
        _autorController = autorController;

        // Novi DTO iz istog razloga kao u IzmenaPosetioca
        Autor = new AutorDTO(_autorController.GetAll().First(a => a.Id == autorId));
        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        // Servis odbija izmjenu ako je autor sef, a iskustvo bi palo ispod 5 godina
        if (_autorController.Izmeni(Autor.ToAutor(), Autor.ToAdresa()) == null)
        {
            MessageBox.Show("Autor je šef izdavača, pa mora imati bar 5 godina iskustva.",
                "Izmena autora", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}