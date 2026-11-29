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
using System.Windows.Threading;

namespace GraslandenSln.Presentatie.GUI
{
    /// <summary>
    /// Interaction logic for Waarnemen.xaml
    /// </summary>
    public partial class Waarnemen : Window
    {
        public Waarnemen()
        {
            InitializeComponent();
        }

        private void TerugButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {

            campusCombobox.SelectedIndex = -1;
            perceelCombobox.SelectedIndex = -1;

            foreach (UIElement control in gridAdd.Children)
            {
                if (control.GetType() == typeof(TextBox))
                {
                    TextBox txtBox = (TextBox)control;
                    txtBox.Text = null;
                }
            }

            foreach (UIElement control in gridAdd.Children)
            {
                if (control.GetType() == typeof(ComboBox))
                {
                    ComboBox comb = (ComboBox)control;
                    comb.SelectedIndex = -1;
                }
            }

        }


        int teller = 0;
        List<ComboBox> comboboxLijstPlant = new List<ComboBox>();
        List<ComboBox> comboboxLijstBedekkingsklasse = new List<ComboBox>();
        List<TextBox> textboxLijstOpmerking = new List<TextBox>();

        private void PlusButton_Click(object sender, RoutedEventArgs e)
        {
            teller++;

            ComboBox PlantCombobox = new ComboBox();
            PlantCombobox.Name = $"PlantTextbox{teller}";

            ComboBox BedekkingsklasseCombobox = new ComboBox();
            BedekkingsklasseCombobox.Name = $"BedekkingsklasseTextbox{teller}";

            TextBox OpmerkingTextbox = new TextBox();
            OpmerkingTextbox.Name = $"OpmerkingTextbox{teller}";


            Grid.SetColumn(PlantCombobox, 1);
            Grid.SetRow(PlantCombobox, teller);
            
            

            Grid.SetColumn(BedekkingsklasseCombobox, 4);
            Grid.SetRow(BedekkingsklasseCombobox, teller);

            Grid.SetColumn(OpmerkingTextbox, 6);
            Grid.SetRow(OpmerkingTextbox, teller);

            gridAdd.Children.Add(PlantCombobox);
            gridAdd.Children.Add(BedekkingsklasseCombobox);
            gridAdd.Children.Add(OpmerkingTextbox);

            comboboxLijstPlant.Add(PlantCombobox);
            comboboxLijstBedekkingsklasse.Add(BedekkingsklasseCombobox);
            textboxLijstOpmerking.Add(OpmerkingTextbox);
            
        }

        private void OpslaanButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
