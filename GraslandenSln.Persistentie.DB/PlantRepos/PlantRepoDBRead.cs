using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Domein.Models.Planten;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.PlantRepos
{
    public class PlantRepoDBRead : IPlantReadRepository
    {
        private readonly string _connectionString;

        public PlantRepoDBRead(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<PlantDto> GetAllPlanten()
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = @"SELECT 
                P.Id,
                P.NederlandseNaam, 
                P.LatijnseNaam, 
                P.EllenbergVocht, 
                P.EllenbergZuur, 
                P.EllenbergStikstof,
                B.Id AS Beoordeling_Id,
                B.Code AS BeoordelingCode,
                B.Naam AS BeoordelingNaam,
                B.Omschrijving AS BeoordelingOmschrijving
                FROM Plantensoort P
                LEFT JOIN Soortenbeoordeling B ON P.Soortenbeoordeling_Id = B.Id";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            List<PlantDto> plantDtos = new List<PlantDto>();

            while (reader.Read())
            {
                int? beoordelingId = reader.IsDBNull(reader.GetOrdinal("Beoordeling_Id")) ? null : reader.GetInt32(reader.GetOrdinal("Beoordeling_Id"));
                string? beoordelingCode = reader.IsDBNull(reader.GetOrdinal("BeoordelingCode")) ? null : reader.GetString(reader.GetOrdinal("BeoordelingCode"));
                string? beoordelingNaam = reader.IsDBNull(reader.GetOrdinal("BeoordelingNaam")) ? null : reader.GetString(reader.GetOrdinal("BeoordelingNaam"));
                string? beoordelingOmschrijving = reader.IsDBNull(reader.GetOrdinal("BeoordelingOmschrijving")) ? null : reader.GetString(reader.GetOrdinal("BeoordelingOmschrijving"));
                SoortenbeoordelingDto? soortenbeoordeling = new SoortenbeoordelingDto(beoordelingId, beoordelingCode, beoordelingNaam, beoordelingOmschrijving);

                int id = reader.GetInt32(reader.GetOrdinal("Id"));
                string? nederlandseNaam = reader.IsDBNull(reader.GetOrdinal("NederlandseNaam")) ? null : reader.GetString(reader.GetOrdinal("NederlandseNaam"));
                string latijnseNaam = reader.GetString(reader.GetOrdinal("LatijnseNaam"));
                double? vocht = reader.IsDBNull(reader.GetOrdinal("EllenbergVocht")) ? null : reader.GetDouble(reader.GetOrdinal("EllenbergVocht"));
                double? zuurte = reader.IsDBNull(reader.GetOrdinal("EllenbergZuur")) ? null : reader.GetDouble(reader.GetOrdinal("EllenbergZuur"));
                double? stikstof = reader.IsDBNull(reader.GetOrdinal("EllenbergStikstof")) ? null : reader.GetDouble(reader.GetOrdinal("EllenbergStikstof"));

                PlantDto plantDto = new PlantDto(id, nederlandseNaam, latijnseNaam, vocht, zuurte, stikstof, soortenbeoordeling);
                plantDtos.Add(plantDto);
            }
            return plantDtos;
        }

        public static int? GetPlantensoortById(SqlConnection connection, SqlTransaction transaction, PlantWaarnemingImportDto plantWaarnemingDto)
        {
            int? plantensoortId = null;
            string zoekPlantIdQuery = @"
                                SELECT Id FROM Plantensoort
                                WHERE LatijnseNaam = @LatijnseNaam;";

            using (SqlCommand zoekPlantIdCommand = new SqlCommand(zoekPlantIdQuery, connection, transaction))
            {
                zoekPlantIdCommand.Parameters.AddWithValue("@LatijnseNaam", plantWaarnemingDto.PlantDto.LatijnseNaam);
                var plantIdResult = zoekPlantIdCommand.ExecuteScalar();

                if (plantIdResult != null)
                    plantensoortId = Convert.ToInt32(plantIdResult);
                else
                    throw new Exception($"Plantensoort '{plantWaarnemingDto.PlantDto.LatijnseNaam}' bestaat niet");
            }

            return plantensoortId;
        }
    }
}
