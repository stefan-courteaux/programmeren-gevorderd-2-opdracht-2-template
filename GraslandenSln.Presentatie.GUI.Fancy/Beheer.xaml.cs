using GraslandenSln.Domein.Managers;
using System.Windows;

namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for Beheer.xaml
    /// </summary>
    public partial class Beheer : Window
    {
        private PlantManager _plantManager;
        private GraslandManager _graslandManager;
        private CampusManager _campusManager;
        private GraslandWaarnemingManager _graslandWaarnemingManager;

        public Beheer(PlantManager plantManager, GraslandManager graslandManager, CampusManager campusManager, GraslandWaarnemingManager graslandWaarnemingManager)
        {
            InitializeComponent();

            _plantManager = plantManager;
            _graslandManager = graslandManager;
            _campusManager = campusManager;
            _graslandWaarnemingManager = graslandWaarnemingManager;
        }

        private void TerugButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void GraslandToevoegenButtonClick(object sender, RoutedEventArgs e)
        {
            GraslandToevoegen graslandToevoegen = new GraslandToevoegen(_campusManager, _graslandManager);
            graslandToevoegen.ShowDialog();
        }

        private void CampusToevoegenButtonClick(object sender, RoutedEventArgs e)
        {
            CampusToevoegen campusToevoegen = new CampusToevoegen(_campusManager);
            campusToevoegen.ShowDialog();
        }

        private void GraslandBeheertypeWijzigenButtonClick(object sender, RoutedEventArgs e)
        {
            BeheertypeWijzigen beheertypeWijzigen = new BeheertypeWijzigen(_campusManager, _graslandManager);
            beheertypeWijzigen.ShowDialog();
        }
    }
}
