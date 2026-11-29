using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Enums;
using GraslandenSln.Domein.Managers;
using System.Windows;
using System.Windows.Controls;

namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for BeheertypeWijzigen.xaml
    /// </summary>
    public partial class BeheertypeWijzigen : Window
    {
        private GraslandManager _graslandManager;
        private CampusManager _campusManager;

        public BeheertypeWijzigen(CampusManager campusManager, GraslandManager graslandManager)
        {
            InitializeComponent();

            _campusManager = campusManager;
            _graslandManager = graslandManager;

            LaadCampusComboBox();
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

        private void CampusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CampusComboBox.SelectedItem is CampusDto geselecteerdeCampus)
            {
                LaadGraslandenVoorCampus(geselecteerdeCampus);
                GraslandComboBox.IsEnabled = true;
            }
        }

        private void LaadGraslandenVoorCampus(CampusDto campusDto)
        {
            GraslandComboBox.ItemsSource = _graslandManager.GetGraslandenByCampusId(campusDto);
            GraslandComboBox.DisplayMemberPath = "Naam";
        }

        public void GraslandComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GraslandComboBox.SelectedItem is GraslandDto geselecteerdGrasland)
            {
                HuidigBeheertypeTextBox.Text = geselecteerdGrasland.Beheertype.ToString();
            }
            else
            {
                HuidigBeheertypeTextBox.Text = string.Empty;
            }

            NieuwBeheertypeComboBox.IsEnabled = true;
            NieuwBeheertypeComboBox.SelectedIndex = -1;
            LaadBeheertypesComboBox();
        }

        public void LaadBeheertypesComboBox()
        {
            if (!Enum.TryParse(HuidigBeheertypeTextBox.Text, out Beheertypes huidigBeheertype))
                return;

            var beheertypes = Enum.GetValues(typeof(Beheertypes))
                                  .Cast<Beheertypes>()
                                  .Where(b => b != huidigBeheertype)
                                  .ToList();

            NieuwBeheertypeComboBox.ItemsSource = beheertypes;
        }

        private void ResetButtonClick(object sender, RoutedEventArgs e)
        {
            ResetVelden();
        }

        private void ResetVelden()
        {
            CampusComboBox.SelectedIndex = -1;
            GraslandComboBox.SelectedIndex = -1;
            GraslandComboBox.IsEnabled = false;
            HuidigBeheertypeTextBox.Text = string.Empty;
            NieuwBeheertypeComboBox.SelectedIndex = -1;
            NieuwBeheertypeComboBox.IsEnabled = false;
        }

        private void OpslaanButtonClick(object sender, RoutedEventArgs e)
        {
            if (CampusComboBox.SelectedItem is null)
            {
                MessageBox.Show("Selecteer een campus.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GraslandComboBox.SelectedItem is null)
            {
                MessageBox.Show("Selecteer een grasland code.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NieuwBeheertypeComboBox.SelectedItem is null)
            {
                MessageBox.Show("Selecteer een nieuw beheertype.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GraslandComboBox.SelectedItem is GraslandDto geselecteerdGrasland)
            {
                _graslandManager.UpdateGraslandBeheertype(geselecteerdGrasland.Id, (Beheertypes)NieuwBeheertypeComboBox.SelectedItem);
            }

            string campus = CampusComboBox.SelectedItem is CampusDto campusDto ? campusDto.Naam : string.Empty;
            string graslandCode = GraslandComboBox.SelectedItem is GraslandDto graslandDto ? graslandDto.Naam : string.Empty;
            string NieuwBeheertype = NieuwBeheertypeComboBox.SelectedItem is Beheertypes nieuwBeheertype ? nieuwBeheertype.ToString() : string.Empty;
            string huidigBeheertype = HuidigBeheertypeTextBox.Text;

            MessageBox.Show(
                $"Beheertype gewijzigd:\n\nCampus: {campus}\nGrasland: {graslandCode}\nVorig beheertype: {huidigBeheertype}\nNieuw beheertype: {NieuwBeheertype}",
                "Wijziging succesvol",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            ResetVelden();
        }
    }
}
