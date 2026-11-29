using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;


namespace GraslandenSln.Persistentie.DB.Campus
{
    public class CampusRepoDBRead : ICampusReadRepository
    {
        private readonly string _connectionString;

        public CampusRepoDBRead(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<CampusDto> GetAllCampussenUitDB()
        {
            List<CampusDto> campusDtos = new List<CampusDto>();

            using SqlConnection connection = new SqlConnection(_connectionString);
            string query = "SELECT Id, Naam FROM Campus";

            using SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("Id"));
                string naam = reader.GetString(reader.GetOrdinal("Naam"));

                CampusDto campus = new CampusDto(id, naam);
                campusDtos.Add(campus);
            }
            return campusDtos;
        }
    }
}
