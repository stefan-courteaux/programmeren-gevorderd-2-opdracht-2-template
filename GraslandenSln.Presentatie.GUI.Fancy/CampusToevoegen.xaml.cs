using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Managers;
using System.Windows;

namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for CampusToevoegen.xaml
    /// </summary>
    public partial class CampusToevoegen : Window
    {
        private CampusManager _campusManager;

        public CampusToevoegen(CampusManager campusManager)
        {
            InitializeComponent();
            _campusManager = campusManager;
        }

        private void TerugButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ResetButtonClick(object sender, RoutedEventArgs e)
        {
            NaamTextBox.Text = string.Empty;
        }

        private void ToevoegenButtonClick(object sender, RoutedEventArgs e)
        {
            string campusNaam = NaamTextBox.Text.Trim();
            campusNaam = char.ToUpper(campusNaam[0]) + campusNaam.Substring(1);

            if (string.IsNullOrEmpty(campusNaam))
            {
                MessageBox.Show("Geef een naam voor de campus in.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CampusImportDto nieuweCampus = new CampusImportDto(campusNaam);

            _campusManager.InsertCampus(nieuweCampus);

            MessageBox.Show(
                $"Campus toegevoegd:\n\nNaam: {campusNaam}",
                "Campus toegevoegd",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
