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
using GraslandenSln.Domein.Managers;

namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PlantManager _plantManager;
        private GraslandWaarnemingManager _graslandWaarnemingManager;
        private GraslandManager _graslandManager;
        private CampusManager _campusManager;

        public MainWindow(PlantManager plantManager, GraslandManager graslandManager, CampusManager campusManager, GraslandWaarnemingManager graslandWaarnemingManager)
        {
            InitializeComponent();

            _plantManager = plantManager;
            _graslandManager = graslandManager;
            _campusManager = campusManager;
            _graslandWaarnemingManager = graslandWaarnemingManager;
        }

        private void BekijkButtonClick(object sender, RoutedEventArgs e)
        {
            BekijkWaarnemingen bekijk = new BekijkWaarnemingen(_plantManager, _graslandManager, _campusManager, _graslandWaarnemingManager);
            bekijk.Show();
        }

        private void WaarnemenButtonClick(object sender, RoutedEventArgs e)
        {
            NieuweWaarneming waarnemen = new NieuweWaarneming(_plantManager, _graslandManager, _campusManager, _graslandWaarnemingManager);
            waarnemen.ShowDialog();
        }

        private void BeheerButtonClick(object sender, RoutedEventArgs e)
        {
            Beheer beheer = new Beheer(_plantManager, _graslandManager, _campusManager, _graslandWaarnemingManager);
            beheer.ShowDialog();
        }
    }
}