using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Domein.Managers;
using GraslandenSln.Persistentie.Bestand.Repositories;
using GraslandenSln.Persistentie.DB.GraslandRepos;
using GraslandenSln.Persistentie.DB.GraslandWaarnemingRepos;
using GraslandenSln.Persistentie.DB.PlantRepos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Presentatie
{
    public class GraslandenStartup
    {
        static void Main(string[] args)
        {
            string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=GraslandenDB;Integrated Security=True;Trust Server Certificate=True";

            IDataImportService dataImportService = new DataImportService();
            IPlantCUDRepository plantCUDRepository = new PlantRepoDBCUD(connectionString);

            IGraslandCUDRepository graslandCUDRepository = new GraslandRepoDBCUD(connectionString);
            IGraslandReadRepository graslandReadRepository = new GraslandRepoDBRead(connectionString);

            IGraslandWaarnemingCUDRepository graslandWaarnemingCUDRepository = new GraslandWaarnemingRepoDBCUD(connectionString);
            IGraslandWaarnemingReadRepository graslandWaarnemingReadRepository = new GraslandWaarnemingRepoDBRead(connectionString);

            PlantManager plantManager = new PlantManager(plantCUDRepository, dataImportService);
            PlantWaarnemingManager plantWaarnemingManager = new PlantWaarnemingManager(dataImportService);
            GraslandWaarnemingManager graslandWaarnemingManager = new GraslandWaarnemingManager(graslandWaarnemingReadRepository, graslandWaarnemingCUDRepository, dataImportService);
            GraslandManager graslandManager = new GraslandManager(graslandReadRepository, graslandCUDRepository, dataImportService);

            GraslandenInitialisatieApp app = new GraslandenInitialisatieApp(plantManager, plantWaarnemingManager, graslandWaarnemingManager, graslandManager);

            app.Run();
        }
    }
}
