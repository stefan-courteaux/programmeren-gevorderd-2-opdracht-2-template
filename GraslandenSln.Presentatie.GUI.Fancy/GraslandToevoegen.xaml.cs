using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Enums;
using GraslandenSln.Domein.Managers;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for GraslandToevoegen.xaml
    /// </summary>
    public partial class GraslandToevoegen : Window
    {
        private GraslandManager _graslandManager;
        private CampusManager _campusManager;

        public GraslandToevoegen(CampusManager campusManager, GraslandManager graslandManager)
        {
            InitializeComponent();

            _campusManager = campusManager;
            _graslandManager = graslandManager;

            LaadCampusComboBox();
            LaadBeheertypesComboBox();
        }

        private void TerugButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void LaadCampusComboBox()
        {
            CampusComboBox.ItemsSource = _campusManager.GetAllCampussenUitDB();
            CampusComboBox.DisplayMemberPath = "Naam";
        }

        public void LaadBeheertypesComboBox()
        {
            BeheertypeComboBox.ItemsSource = Enum.GetValues(typeof(Beheertypes));
        }

        private void OppervlakteTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Sta enkel cijfers (0-9) toe; blokkeer ".", "," en al de rest.
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void ResetButtonClick(object sender, RoutedEventArgs e)
        {
            CampusComboBox.SelectedIndex = -1;
            OppervlakteTextBox.Text = string.Empty;
            BeheertypeComboBox.SelectedIndex = -1;
        }

        private void ToevoegenButtonClick(object sender, RoutedEventArgs e)
        {
            CampusDto? campusDto = CampusComboBox.SelectedItem as CampusDto;
            string? campus = campusDto?.Naam;
            string? beheertype = BeheertypeComboBox.SelectedItem.ToString();
            int graslandNummer = _graslandManager.GetGraslandCountByCampusId(campusDto?.Id ?? 0) + 1;

            if (campusDto == null)
            {
                MessageBox.Show("Selecteer een campus.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validatie: oppervlakte ingevuld en geldig (geheel getal)?
            if (!int.TryParse(OppervlakteTextBox.Text, out int oppervlakte) || oppervlakte <= 0)
            {
                MessageBox.Show("Geef een geldige oppervlakte in m² in (geheel getal, geen komma of punt).",
                    "Ongeldige invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validatie: typebeheer geselecteerd?
            if (beheertype == null)
            {
                MessageBox.Show("Selecteer een typebeheer.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            campus = campus?.Substring(0, 4).ToUpper();
            if(!campus.Contains("IJ"))
                campus = campus.Substring(0, 3);

            campus += graslandNummer.ToString();

            GraslandImportDto nieuwGrasland = new GraslandImportDto(campus, oppervlakte, Enum.Parse<Beheertypes>(beheertype));
            _graslandManager.InsertGrasland(nieuwGrasland);

            MessageBox.Show(
                $"Grasland toegevoegd:\n\nCampus: {campus}\nOppervlakte: {oppervlakte} m²\nTypebeheer: {beheertype}",
                "Grasland toegevoegd",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
