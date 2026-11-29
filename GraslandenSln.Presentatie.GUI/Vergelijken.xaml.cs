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
    /// Interaction logic for Vergelijken.xaml
    /// </summary>
    public partial class Vergelijken : Window
    {
        public Vergelijken()
        {
            InitializeComponent();
        }

        private void VergelijkButton_Click(object sender, RoutedEventArgs e)
        {
            

            this.Close();

            Bekijk bekijk = new Bekijk();
            bekijk.Show();
        }
    }
}
