using System.Windows;

namespace GraslandenSln.Presentatie.GUI
{
    /// <summary>
    /// Interaction logic for Beheer.xaml
    /// </summary>
    public partial class Beheer : Window
    {
        public Beheer()
        {
            InitializeComponent();
        }

        private void TerugButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void GraslandToevoegenButtonClick(object sender, RoutedEventArgs e)
        {
            GraslandToevoegen graslandToevoegen = new GraslandToevoegen();
            graslandToevoegen.ShowDialog();
        }

        private void CampusToevoegenButtonClick(object sender, RoutedEventArgs e)
        {
            CampusToevoegen campusToevoegen = new CampusToevoegen();
            campusToevoegen.ShowDialog();
        }

        private void GraslandBeheertypeWijzigenButtonClick(object sender, RoutedEventArgs e)
        { 
            GraslandBeheertypeWijzigen graslandBeheertypeWijzigen = new GraslandBeheertypeWijzigen();
            graslandBeheertypeWijzigen.ShowDialog();
        }
    }
}
