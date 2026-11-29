using DocumentFormat.OpenXml.Wordprocessing;
using GraslandenSln.Domein.Dtos.Export;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Domein.Managers;
using GraslandenSln.Persistentie.Bestand.BestandIO;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for Bekijk.xaml
    /// </summary>
    public partial class BekijkWaarnemingen : Window
    {
        private PlantManager _plantManager;
        private GraslandManager _graslandManager;
        private CampusManager _campusManager;
        private GraslandWaarnemingManager _graslandWaarnemingManager;

        public BekijkWaarnemingen(PlantManager plantManager, GraslandManager graslandManager, CampusManager campusManager, GraslandWaarnemingManager graslandWaarnemingManager)
        {
            InitializeComponent();

            _plantManager = plantManager;
            _graslandManager = graslandManager;
            _campusManager = campusManager;
            _graslandWaarnemingManager = graslandWaarnemingManager;

            LaadCampusComboBox();
        }

        public BekijkWaarnemingen(
    PlantManager plantManager,
    GraslandManager graslandManager,
    CampusManager campusManager,
    GraslandWaarnemingManager graslandWaarnemingManager,
    CampusDto campus,
    GraslandDto grasland,
    int jaartal)
    : this(
        plantManager,
        graslandManager,
        campusManager,
        graslandWaarnemingManager)
        {
            CampusComboBox.SelectedItem = campus;
            GraslandComboBox.SelectedItem = grasland;
            JaartalComboBox.SelectedItem = jaartal;

            LaadWaarneming(jaartal, grasland);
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

        private void GraslandComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GraslandComboBox.SelectedItem is GraslandDto geselecteerdGrasland)
            {
                LaadJaartallenVoorGrasland(geselecteerdGrasland.Id);
                JaartalComboBox.IsEnabled = true;
            }
        }

        private void LaadJaartallenVoorGrasland(int graslandId)
        {
            JaartalComboBox.ItemsSource = _graslandWaarnemingManager.GetDatumsByGraslandId(graslandId).Select(d => d.Year).Distinct().OrderBy(y => y).ToList();
        }

        private void TerugButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void JaartalComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (JaartalComboBox.SelectedItem is not int geselecteerdJaartal)
                return;
            if (GraslandComboBox.SelectedItem is not GraslandDto geselecteerdGrasland)
                return;
            List<int> jaren = _graslandWaarnemingManager
                .GetDatumsByGraslandId(geselecteerdGrasland.Id)
                .Select(d => d.Year)
                .Distinct()
                .OrderBy(y => y)
                .Where(y => y != geselecteerdJaartal)
                .ToList();
            VergelijkJaartalComboBox.ItemsSource = jaren;
        }

        private void VergelijkButton_Click(object sender, RoutedEventArgs e)
        {
            // Validatie: jaar geselecteerd om te vergelijken?
            if (VergelijkJaartalComboBox.SelectedItem is not int vergelijkJaar)
            {
                MessageBox.Show("Selecteer een jaar om te vergelijken.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CampusComboBox.SelectedItem is not CampusDto campus)
                return;

            if (GraslandComboBox.SelectedItem is not GraslandDto grasland)
                return;

            BekijkWaarnemingen venster = new BekijkWaarnemingen(
                _plantManager,
                _graslandManager,
                _campusManager,
                _graslandWaarnemingManager,
                campus,
                grasland,
                vergelijkJaar);

            venster.Show();
        }

        private void BekijkButton_Click(object sender, RoutedEventArgs e)
        {
            // Validatie: campus geselecteerd?
            if (CampusComboBox.SelectedItem is null)
            {
                MessageBox.Show("Selecteer een campus.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validatie: grasland geselecteerd?
            if (GraslandComboBox.SelectedItem is null)
            {
                MessageBox.Show("Selecteer een perceel.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validatie: jaar geselecteerd in filter?
            if (JaartalComboBox.SelectedItem is null)
            {
                MessageBox.Show("Selecteer een jaartal.", "Ontbrekende invoer",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (JaartalComboBox.SelectedItem is int geselecteerdJaartal && GraslandComboBox.SelectedItem is GraslandDto geselecteerdGrasland)
            {
                LaadWaarneming(geselecteerdJaartal, geselecteerdGrasland);
            }
        }

        private void LaadWaarneming(int geselecteerdJaartal, GraslandDto geselecteerdGrasland)
        {
            GraslandWaarnemingDto graslandWaarnemingDto =
                _graslandWaarnemingManager.GetGraslandWaarnemingByGraslandId(geselecteerdGrasland.Id, geselecteerdJaartal);

            PlantWaarnemingenListView.ItemsSource = graslandWaarnemingDto.PlantWaarnemingenDtos;

            VergelijkJaartalComboBox.IsEnabled = true;

            InformatiePaneelInvullen(geselecteerdGrasland, graslandWaarnemingDto);
        }

        private void ExporteerExcelButton_Click(object sender, RoutedEventArgs e)
        {
            if (JaartalComboBox.SelectedItem is not int geselecteerdJaartal)

            {
                MessageBox.Show("Selecteer een jaartal.", "Ontbrekende invoer",
                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Suggereer een bestandsnaam met datum, zodat opeenvolgende exports niet overschrijven.
            string standaardNaam = $"Graslanden_export_{DateTime.Now:yyyy-MM-dd}.xlsx";

            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Exporteer alle data naar Excel",
                Filter = "Excel-werkmap (*.xlsx)|*.xlsx",
                DefaultExt = ".xlsx",
                FileName = standaardNaam,
                AddExtension = true,
                OverwritePrompt = true
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            string pad = dialog.FileName;

            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            try
            {
                List<ExportRijDto> rijen = VerzamelExportRijen(geselecteerdJaartal);

                IExcelExportBestandIO export = new ExcelExportBestandIO();
                export.SchrijfAlleDataNaarExcel(pad, rijen);

                Mouse.OverrideCursor = null;

                MessageBoxResult keuze = MessageBox.Show(
                    $"Export gelukt.\n\nBestand: {pad}\n\nWil je het bestand nu openen?",
                    "Export voltooid",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (keuze == MessageBoxResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(pad) { UseShellExecute = true });
                }
            }
            catch (IOException ioEx)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show(
                    $"Kan niet wegschrijven naar '{pad}'. Mogelijk is het bestand nog geopend in Excel.\n\nDetails: {ioEx.Message}",
                    "Export mislukt",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show(
                    $"Er ging iets mis tijdens de export.\n\nDetails: {ex.Message}",
                    "Export mislukt",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        private List<ExportRijDto> VerzamelExportRijen(int jaartal)
        {

            List<ExportRijDto> rijen = new List<ExportRijDto>();

            List<CampusDto> campussen = _campusManager.GetAllCampussenUitDB();

            foreach (CampusDto campus in campussen)
            {
                List<GraslandDto> graslanden = _graslandManager.GetGraslandenByCampusId(campus);

                foreach (GraslandDto grasland in graslanden)
                {
                    GraslandWaarnemingDto? waarneming = null;
                    try
                    {
                        waarneming = _graslandWaarnemingManager.GetGraslandWaarnemingByGraslandId(grasland.Id, jaartal);
                    }
                    catch
                    {
                        // Geen waarneming voor dit grasland — we voegen toch een rij toe (zie hieronder).
                    }

                    if (waarneming == null || waarneming.PlantWaarnemingenDtos == null || waarneming.PlantWaarnemingenDtos.Count == 0)
                    {
                        rijen.Add(new ExportRijDto(
                            Campus: campus.Naam,
                            Grasland: grasland.Naam,
                            Oppervlakte: grasland.Oppervlakte,
                            Beheertype: grasland.Beheertype,
                            WaarnemingsDatum: null,
                            LatijnseNaam: null,
                            NederlandseNaam: null,
                            EllenbergVocht: null,
                            EllenbergZuur: null,
                            EllenbergStikstof: null,
                            Beoordeling: null,
                            Bedekking: null,
                            AantalHaarden: null,
                            Opmerking: null));
                        continue;
                    }

                    foreach (PlantWaarnemingDto pw in waarneming.PlantWaarnemingenDtos)
                    {
                        rijen.Add(new ExportRijDto(
                            Campus: campus.Naam,
                            Grasland: grasland.Naam,
                            Oppervlakte: grasland.Oppervlakte,
                            Beheertype: grasland.Beheertype,
                            WaarnemingsDatum: waarneming.Datum,
                            LatijnseNaam: pw.PlantDto?.LatijnseNaam,
                            NederlandseNaam: pw.PlantDto?.NederlandseNaam,
                            EllenbergVocht: pw.PlantDto?.EllenbergVocht,
                            EllenbergZuur: pw.PlantDto?.EllenbergZuur,
                            EllenbergStikstof: pw.PlantDto?.EllenbergStikstof,
                            Beoordeling: pw.PlantDto?.Soortenbeoordeling?.Code,
                            Bedekking: pw.BedekkingWeergave,
                            AantalHaarden: pw.AantalHaarden,
                            Opmerking: pw.Opmerking));
                    }
                }
            }

            return rijen;
        }

        private void InformatiePaneelInvullen(GraslandDto geselecteerdGrasland, GraslandWaarnemingDto graslandWaarnemingDto)
        {
            PerceelTextBlock.Text = $"Perceel: {geselecteerdGrasland.Naam}";
            OppervlakteTextBlock.Text = $"Oppervlakte: {geselecteerdGrasland.Oppervlakte}";
            TypebeheerTextBlock.Text = $"Beheertype: {geselecteerdGrasland.Beheertype}";
            AantalSoortenTextBlock.Text = $"Aantal soorten: {graslandWaarnemingDto.PlantWaarnemingenDtos.Count}";
            AantalSleutelsoortenTextBlock.Text = $"Aantal sleutelsoorten: {graslandWaarnemingDto.PlantWaarnemingenDtos.Count(p => p.PlantDto?.Soortenbeoordeling?.Id == 1)}";
            AantalBegeleidendeSoortenTextBlock.Text = $"Aantal begeleidende soorten: {graslandWaarnemingDto.PlantWaarnemingenDtos.Count(p => p.PlantDto?.Soortenbeoordeling?.Id == 2)}";
            AantalAlgemeneSoortenTextBlock.Text = $"Aantal algemene soorten: {graslandWaarnemingDto.PlantWaarnemingenDtos.Count(p => p.PlantDto?.Soortenbeoordeling?.Id == 3)}";
            AantalRuderaleSoortenTextBlock.Text = $"Aantal ruderale soorten: {graslandWaarnemingDto.PlantWaarnemingenDtos.Count(p => p.PlantDto?.Soortenbeoordeling?.Id == 4)}";
            AantalInvasieveSoortenTextBlock.Text = $"Aantal invasieve soorten: {graslandWaarnemingDto.PlantWaarnemingenDtos.Count(p => p.PlantDto?.Soortenbeoordeling?.Id == 5)}";
        }
    }
}
