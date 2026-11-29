using System.Configuration;
using System.Data;
using System.Windows;

namespace GraslandenSln.Presentatie.GUI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        private void AppStartup(object sender, StartupEventArgs e)
        {
            MainWindow startscherm = new MainWindow();

            startscherm.Title = "Start";
        }
        
    }

}
