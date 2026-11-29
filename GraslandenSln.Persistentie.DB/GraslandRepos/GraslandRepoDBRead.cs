using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Enums;
using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Persistentie.DB.Campus;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.GraslandRepos
{

    public class GraslandRepoDBRead : IGraslandReadRepository
    {
        private readonly string _connectionString;

        public GraslandRepoDBRead(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<GraslandDto> GetAllGraslandenUitDB()
        {
            List<GraslandDto> graslandDtos = new List<GraslandDto>();

            using SqlConnection connection = new SqlConnection(_connectionString);
            string query = "SELECT Id, Code, Oppervlakte, Typebeheer FROM Grasland";

            using SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("Id"));
                string naam = reader.GetString(reader.GetOrdinal("Code"));
                double oppervlakte = reader.GetDouble(reader.GetOrdinal("Oppervlakte"));
                Beheertypes beheertype = Enum.Parse<Beheertypes>(reader.GetString(reader.GetOrdinal("Typebeheer")));

                GraslandDto graslandDto = new GraslandDto(id, naam, oppervlakte, beheertype);
                graslandDtos.Add(graslandDto);
            }
            return graslandDtos;
        }

        public List<GraslandDto> GetGraslandenByCampusId(CampusDto campusDto)
        {
            List<GraslandDto> graslandDtos = new List<GraslandDto>();

            using SqlConnection connection = new SqlConnection(_connectionString);
            string query = @"
                SELECT Id, Code, Oppervlakte, Typebeheer
                FROM Grasland
                WHERE Campus_Id = @CampusId;";

            using SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            command.Parameters.AddWithValue("@CampusId", campusDto.Id);         
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("Id"));
                string naam = reader.GetString(reader.GetOrdinal("Code"));
                double oppervlakte = reader.GetDouble(reader.GetOrdinal("Oppervlakte"));
                Beheertypes beheertype = Enum.Parse<Beheertypes>(reader.GetString(reader.GetOrdinal("Typebeheer")));

                GraslandDto graslandDto = new GraslandDto(id, naam, oppervlakte, beheertype);
                graslandDtos.Add(graslandDto);
            }
            return graslandDtos;
        }

        public int GetGraslandCountByCampusId(int campusId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT COUNT(*)
                FROM Grasland
                WHERE Campus_Id = @CampusId;";

            using SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            command.Parameters.AddWithValue("@CampusId", campusId);
            int count = (int)command.ExecuteScalar();

            return count;
        }
    }
}
