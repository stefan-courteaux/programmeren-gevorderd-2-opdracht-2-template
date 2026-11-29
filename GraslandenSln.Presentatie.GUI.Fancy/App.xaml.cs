using System.Configuration;
using System.Data;
using System.Windows;
using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Domein.Managers;
using GraslandenSln.Persistentie.DB.PlantRepos;
using GraslandenSln.Persistentie.DB.GraslandRepos;
using GraslandenSln.Persistentie.DB.WaarnemingRepos;
using GraslandenSln.Persistentie.DB.Campus;
using GraslandenSln.Persistentie.DB.GraslandWaarnemingRepos;

namespace GraslandenSln.Presentatie.GUI.Fancy
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private const string ConnectionString =
            @"Data Source =.\SQLEXPRESS;Initial Catalog = GraslandenDB; Integrated Security = True; Encrypt=True;Trust Server Certificate=True";

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            IPlantReadRepository plantReadRepository = new PlantRepoDBRead(ConnectionString);
            IPlantCUDRepository plantCUDRepository = new PlantRepoDBCUD(ConnectionString);

            IGraslandReadRepository graslandReadRepository = new GraslandRepoDBRead(ConnectionString);
            IGraslandCUDRepository graslandCUDRepository = new GraslandRepoDBCUD(ConnectionString);

            ICampusReadRepository campusReadRepository = new CampusRepoDBRead(ConnectionString);
            ICampusCUDRepository campusCUDRepository = new CampusRepoDBCUD(ConnectionString);

            IGraslandWaarnemingReadRepository graslandWaarnemingReadRepository = new GraslandWaarnemingRepoDBRead(ConnectionString);
            IGraslandWaarnemingCUDRepository graslandWaarnemingCUDRepository = new GraslandWaarnemingRepoDBCUD(ConnectionString);

            PlantManager plantManager = new PlantManager(plantReadRepository, plantCUDRepository);
            GraslandManager graslandManager = new GraslandManager(graslandReadRepository, graslandCUDRepository);
            CampusManager campusManager = new CampusManager(campusReadRepository, campusCUDRepository);
            GraslandWaarnemingManager graslandWaarnemingManager = new GraslandWaarnemingManager(graslandWaarnemingReadRepository, graslandWaarnemingCUDRepository);

            MainWindow mainWindow = new MainWindow(plantManager, graslandManager, campusManager, graslandWaarnemingManager);
            mainWindow.Show();
        }
    }
}
