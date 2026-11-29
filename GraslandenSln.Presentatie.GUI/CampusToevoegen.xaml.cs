using System.Windows;

namespace GraslandenSln.Presentatie.GUI
{
    /// <summary>
    /// Interaction logic for CampusToevoegen.xaml
    /// </summary>
    public partial class CampusToevoegen : Window
    {
        public CampusToevoegen()
        {
            InitializeComponent();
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
            string naam = NaamTextBox.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(naam))
            {
                MessageBox.Show("Geef een naam voor de campus in.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show(
                $"Campus toegevoegd:\n\nNaam: {naam}",
                "Campus toegevoegd",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
