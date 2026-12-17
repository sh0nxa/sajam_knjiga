using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

public partial class IzmenaKnjige : Window
{
    private readonly KnjigaController _knjigaController;

    public KnjigaDTO Knjiga { get; set; }

    public IzmenaKnjige(KnjigaController knjigaController, AutorController autorController,
        IzdavacController izdavacController, int knjigaId)
    {
        InitializeComponent();
        _knjigaController = knjigaController;

        // Novi DTO iz istog razloga kao u IzmenaPosetioca
        Knjiga = new KnjigaDTO(_knjigaController.GetAll().First(k => k.Id == knjigaId));
        Forma.PopuniListe(izdavacController.GetAll(), autorController.GetAll());
        Forma.OznaciAutore(Knjiga.AutorIds);
        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        _knjigaController.Izmeni(Knjiga.ToKnjiga(), Knjiga.AutorIds);
        Close();
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}