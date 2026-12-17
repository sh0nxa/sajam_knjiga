using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WPF.DTO;

namespace SajamKnjiga.WPF.View;

// Polja za unos knjige. DataContext joj postavlja prozor i to je KnjigaDTO.
public partial class KnjigaForma : UserControl
{
    public KnjigaForma()
    {
        InitializeComponent();
    }

    // Prozor ovdje proslijedi izdavace i autore iz kojih se bira
    public void PopuniListe(List<Izdavac> izdavaci, List<Autor> autori)
    {
        ListaIzdavaca.ItemsSource = izdavaci.Select(i => new IzdavacDTO(i)).ToList();
        ListaAutora.ItemsSource = autori.Select(a => new AutorDTO(a)).ToList();
    }

    // Poziva se na svaki klik u listi: DTO dobije ID-jeve svih oznacenih autora
    private void ListaAutora_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is KnjigaDTO knjiga)
        {
            knjiga.AutorIds = ListaAutora.SelectedItems.Cast<AutorDTO>().Select(a => a.Id).ToList();
        }
    }
}