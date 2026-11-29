using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GraslandenSln.Presentatie.GUI
{
    /// <summary>
    /// Interaction logic for GraslandToevoegen.xaml
    /// </summary>
    public partial class GraslandToevoegen : Window
    {
        public GraslandToevoegen()
        {
            InitializeComponent();
        }

        private void TerugButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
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
            TypebeheerComboBox.SelectedIndex = -1;
        }

        private void ToevoegenButtonClick(object sender, RoutedEventArgs e)
        {
            // Validatie: campus geselecteerd?
            if (CampusComboBox.SelectedItem is not ComboBoxItem campusItem)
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
            if (TypebeheerComboBox.SelectedItem is not ComboBoxItem typebeheerItem)
            {
                MessageBox.Show("Selecteer een typebeheer.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string campus = campusItem.Content?.ToString() ?? string.Empty;
            string typebeheer = typebeheerItem.Content?.ToString() ?? string.Empty;

            MessageBox.Show(
                $"Grasland toegevoegd:\n\nCampus: {campus}\nOppervlakte: {oppervlakte} m²\nTypebeheer: {typebeheer}",
                "Grasland toegevoegd",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
