using System.Windows.Controls;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WPF.View;

// Polja za unos posetioca. Koriste je i dijalog za dodavanje i dijalog za izmjenu.
public partial class PosetilacForma : UserControl
{
    public PosetilacForma()
    {
        InitializeComponent();
        Statusi.ItemsSource = Enum.GetValues<StatusPosetioca>();
    }
}