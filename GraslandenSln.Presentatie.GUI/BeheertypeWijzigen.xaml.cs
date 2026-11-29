using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;


namespace GraslandenSln.Presentatie.GUI
{
    /// <summary>
    /// Interaction logic for BeheertypeWijzigen.xaml
    /// </summary>
    public partial class GraslandBeheertypeWijzigen : Window
    {
        public GraslandBeheertypeWijzigen()
        {
            InitializeComponent();
        }

        private void TerugButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void CampusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GraslandCodeComboBox.IsEnabled = CampusComboBox.SelectedItem != null;
        }

        private void ResetButtonClick(object sender, RoutedEventArgs e)
        {
            CampusComboBox.SelectedIndex = -1;
            GraslandCodeComboBox.SelectedIndex = -1;
            GraslandCodeComboBox.IsEnabled = false;
            NieuwBeheertypeComboBox.SelectedIndex = -1;
        }

        private void OpslaanButtonClick(object sender, RoutedEventArgs e)
        {
            if (CampusComboBox.SelectedItem is not ComboBoxItem campusItem)
            {
                MessageBox.Show("Selecteer een campus.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GraslandCodeComboBox.SelectedItem is not ComboBoxItem graslandItem)
            {
                MessageBox.Show("Selecteer een grasland code.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NieuwBeheertypeComboBox.SelectedItem is not ComboBoxItem beheertypeItem)
            {
                MessageBox.Show("Selecteer een nieuw beheertype.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string campus = campusItem.Content?.ToString() ?? string.Empty;
            string graslandCode = graslandItem.Content?.ToString() ?? string.Empty;
            string beheertype = beheertypeItem.Content?.ToString() ?? string.Empty;

            MessageBox.Show(
                $"Beheertype gewijzigd:\n\nCampus: {campus}\nGrasland code: {graslandCode}\nNieuw beheertype: {beheertype}",
                "Beheertype gewijzigd",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
