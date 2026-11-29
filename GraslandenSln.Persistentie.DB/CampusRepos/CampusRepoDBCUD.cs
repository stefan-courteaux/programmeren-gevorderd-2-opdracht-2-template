using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.Campus
{
    public class CampusRepoDBCUD : ICampusCUDRepository
    {
        private readonly string _connectionString;

        // Constructor om de database connectiestring te ontvangen
        public CampusRepoDBCUD(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void InsertCampus(CampusImportDto campusDto)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            // We voegen alleen de Naam in. De database genereert zelf het Id.
            string query = "INSERT INTO Campus (Naam) VALUES (@Naam)";
            connection.Open();

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Naam", campusDto.Naam);

            command.ExecuteNonQuery();
        }
    }
}
