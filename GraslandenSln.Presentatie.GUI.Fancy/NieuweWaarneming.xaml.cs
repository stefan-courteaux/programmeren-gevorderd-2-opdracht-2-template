using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Managers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for Waarnemen.xaml
    /// </summary>
    /// 
    public class WaarnemingRow : INotifyPropertyChanged
    {
        public PlantDto Plant { get; set; }
        public string? Opmerking { get; set; }
        public int? AantalHaarden {  get; set; }

        private BedekkingsklasseDto _bedekkingsklasse;

        public BedekkingsklasseDto Bedekkingsklasse
        {
            get => _bedekkingsklasse;
            set
            {
                if (_bedekkingsklasse != value)
                {
                    _bedekkingsklasse = value;
                    OnPropertyChanged(nameof(Bedekkingsklasse));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public partial class NieuweWaarneming : Window
    {
        private PlantManager _plantManager;
        private GraslandManager _graslandManager;
        private CampusManager _campusManager;
        private GraslandWaarnemingManager _graslandWaarnemingManager;

        public ObservableCollection<WaarnemingRow> Rows { get; set; }
        public List<PlantDto> Planten { get; set; }
        public List<BedekkingsklasseDto> Bedekkingsklasses { get; set; }

        public NieuweWaarneming(PlantManager plantManager, GraslandManager graslandManager, CampusManager campusManager, GraslandWaarnemingManager graslandWaarnemingManager)
        {
            InitializeComponent();

            _plantManager = plantManager;
            _graslandManager = graslandManager;
            _campusManager = campusManager;
            _graslandWaarnemingManager = graslandWaarnemingManager;

            Planten = _plantManager.GetAllPlantenUitDB();
            Bedekkingsklasses = _graslandWaarnemingManager.GetAllBedekkingsklassesUitDB();

            LaadCampusComboBox();

            Rows = new ObservableCollection<WaarnemingRow>
            {
                new WaarnemingRow()
            };

            DataContext = this;
        }

        private void TerugButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void PlantComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                string filter = comboBox.Text.ToLower();
                if (filter.Length < 3)
                {
                    comboBox.ItemsSource = null;
                    comboBox.IsDropDownOpen = false;
                    return;
                }

                comboBox.ItemsSource = Planten.FindAll(p => p.LatijnseNaam.ToLower().Contains(filter));

                comboBox.IsDropDownOpen = true;
                var textBox = comboBox?.Template.FindName("PART_EditableTextBox", comboBox) as TextBox;

                if (textBox != null)
                {
                    // Move caret to the end and clear selection highlight
                    textBox.SelectionStart = textBox.Text.Length;
                    textBox.SelectionLength = 0;
                }

            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            CampusComboBox.SelectedIndex = -1;
            GraslandComboBox.SelectedIndex = -1;

            Rows.Clear();
            Rows.Add(new WaarnemingRow());
        }

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {
            Rows.Add(new WaarnemingRow());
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

        private void ToggleOpmerkingButton_Click(object sender, RoutedEventArgs e)
        {
            Button? button = sender as Button;
            Grid? grid = button.Tag as Grid;

            if (grid != null)
            {
                if(grid.Visibility == Visibility.Visible)
                {
                    grid.Visibility = Visibility.Collapsed;
                }
                else
                {
                    grid.Visibility = Visibility.Visible;
                }
            }
        }

        private void OpslaanButton_Click(object sender, RoutedEventArgs e)
        {
            // Validatie: campus geselecteerd?
            if (CampusComboBox.SelectedItem is not CampusDto campusItem)
            {
                MessageBox.Show("Selecteer een campus.", "Ontbrekende invoer", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validatie: grasland (perceel) geselecteerd?
            if (GraslandComboBox.SelectedItem is not GraslandDto perceelItem)
            {
                MessageBox.Show("Selecteer een perceel.", "Ontbrekende invoer", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string campus = campusItem.Naam ?? string.Empty;
            string perceel = perceelItem.Naam ?? string.Empty;

            var plantenWaarnemingen = new List<PlantWaarnemingDto>();

            foreach (var row in Rows)
            {
                // Alleen rijen toevoegen waar een plant en bedekkingsklasse is gekozen
                if (row.Plant == null || row.Bedekkingsklasse == null)
                    continue;

                plantenWaarnemingen.Add(new PlantWaarnemingDto(
                    row.Plant,
                    row.Bedekkingsklasse,
                    row.AantalHaarden,
                    row.Opmerking
                ));
            }

            if (plantenWaarnemingen.Count == 0)
            {
                MessageBox.Show("Voeg minstens één geldige plantwaarneming toe.", "Geen waarnemingen", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Hoofdobject maken
            var waarneming = new GraslandWaarnemingDto(
                -1, // Dit ID wordt in de DB gegenereerd, we geven -1 mee als dummy
                DateTime.Now,
                plantenWaarnemingen
            );

            try
            {
                // Nieuwe methode aanroepen met het DTO én het ID van het grasland
                _graslandWaarnemingManager.InsertGraslandWaarnemingVanuitUI(waarneming, perceelItem.Id);

                MessageBox.Show(
                    $"Waarneming succesvol toegevoegd:\n\nCampus: {campus}\nGrasland: {perceel}",
                    "Waarneming toegevoegd",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Optioneel: Maak na opslaan de velden weer netjes leeg voor de volgende invoer
                ResetButton_Click(this, new RoutedEventArgs());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er ging iets mis met opslaan in de database:\n{ex.Message}", "Database Fout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
