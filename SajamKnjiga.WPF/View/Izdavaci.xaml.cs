using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

// Prozor iz menija File > Open > Izdavaci
public partial class Izdavaci : Window
{
    public List<IzdavacDTO> ListaIzdavaca { get; set; }

    public Izdavaci(IzdavacController izdavacController)
    {
        InitializeComponent();
        ListaIzdavaca = izdavacController.GetAll().Select(i => new IzdavacDTO(i)).ToList();
        DataContext = this;
    }
}