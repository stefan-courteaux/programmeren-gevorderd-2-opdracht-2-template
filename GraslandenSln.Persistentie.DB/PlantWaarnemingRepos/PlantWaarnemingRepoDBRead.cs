using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.WaarnemingRepos
{
    public class PlantWaarnemingRepoDBRead : IPlantWaarnemingReadRepository
    {
        private readonly string _connectionString;

        public PlantWaarnemingRepoDBRead(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<PlantWaarnemingImportDto> GetAllPlantWaarnemingenUitDB()
        {
            throw new NotImplementedException();
        }
    }
}
