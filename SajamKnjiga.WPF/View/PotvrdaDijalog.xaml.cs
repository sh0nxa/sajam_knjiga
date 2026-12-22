using System.Windows;

namespace SajamKnjiga.WPF.View;

// Pitanje sa dva dugmeta. MessageBox ovdje ne moze, jer specifikacija trazi dugmad
// Potvrdi i Odustani, i da dijalog bude centriran na prozor koji ga je otvorio.
public partial class PotvrdaDijalog : Window
{
    public PotvrdaDijalog(string naslov, string poruka, string potvrdi, string odustani)
    {
        InitializeComponent();
        Title = naslov;
        Poruka.Text = poruka;
        DugmePotvrdi.Content = potvrdi;
        DugmeOdustani.Content = odustani;
    }

    // DialogResult = true zatvara dijalog, a ShowDialog() vraca true
    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }
}