using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Persistentie.DB.BedekkingsklasseRepos;
using GraslandenSln.Persistentie.DB.PlantRepos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.WaarnemingRepos
{
    public class PlantWaarnemingRepoDBCUD : IPlantWaarnemingCUDRepository
    {
        private readonly string _connectionString;

        public PlantWaarnemingRepoDBCUD(string connnectionString)
        {
            _connectionString = connnectionString;
        }
    }
}
