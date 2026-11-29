using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GraslandenSln.Presentatie.GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BekijkButtonClick(object sender, RoutedEventArgs e)
        {
            Bekijk bekijk = new Bekijk();
            bekijk.Show();
        }

        private void WaarnemenButtonClick(object sender, RoutedEventArgs e)
        {
            Waarnemen waarnemen = new Waarnemen();
            waarnemen.ShowDialog();
        }

        private void BeheerButtonClick(object sender, RoutedEventArgs e)
        {
            Beheer beheer = new Beheer();
            beheer.ShowDialog();
        }
    }
}