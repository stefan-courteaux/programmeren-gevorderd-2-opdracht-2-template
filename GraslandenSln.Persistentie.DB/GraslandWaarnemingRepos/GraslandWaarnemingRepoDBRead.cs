using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.GraslandWaarnemingRepos
{
    public class GraslandWaarnemingRepoDBRead : IGraslandWaarnemingReadRepository
    {
        private readonly string _connectionString;

        public GraslandWaarnemingRepoDBRead(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<GraslandWaarnemingDto> GetAllGraslandWaarnemingen()
        {
            throw new NotImplementedException();
        }

        public List<DateTime> GetDatumsByGraslandId(int graslandId)
        {
            List<DateTime> datums = new List<DateTime>();

            using SqlConnection connection = new SqlConnection(_connectionString);
            string query = "SELECT Datum FROM GraslandWaarneming WHERE Grasland_Id = @Grasland_Id";

            using SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            command.Parameters.AddWithValue("@Grasland_Id", graslandId);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                datums.Add(reader.GetDateTime(reader.GetOrdinal("Datum")));
            }
            return datums;
        }

        public List<BedekkingsklasseDto> GetAllBedekkingsklassesUitDB()
        {
            List<BedekkingsklasseDto> bedekkingsklasseDtos = new List<BedekkingsklasseDto>();

            using SqlConnection connection = new SqlConnection(_connectionString);
            string query = "SELECT Id, Code, Naam, Omschrijving FROM Bedekkingsklasse;";

            using SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int id = reader.GetInt32(reader.GetOrdinal("Id"));
                string code = reader.GetString(reader.GetOrdinal("Code"));
                string naam = reader.GetString(reader.GetOrdinal("Naam"));
                string omschrijving = reader.GetString(reader.GetOrdinal("Omschrijving"));

                BedekkingsklasseDto bedekkingsklasseDto = new BedekkingsklasseDto(id, code, naam, omschrijving);
                bedekkingsklasseDtos.Add(bedekkingsklasseDto);
            }
            return bedekkingsklasseDtos;
        }

        public GraslandWaarnemingDto GetGraslandWaarnemingByGraslandId(int graslandId,int jaartal)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

            string query = @"
                    SELECT 
                        ps.Id,
                        ps.NederlandseNaam,
                        ps.LatijnseNaam,
                        ps.EllenbergVocht,
                        ps.EllenbergZuur,
                        ps.EllenbergStikstof,
                        pw.AantalHaarden,
                        pw.Opmerkingen,
                        gw.Id AS GraslandWaarneming_Id,
                        gw.Datum AS GraslandWaarnemingDatum,
                        sb.Id AS Beoordeling_Id,
                        sb.Code AS BeoordelingCode,
                        sb.Naam AS BeoordelingNaam,
                        sb.Omschrijving AS BeoordelingOmschrijving,
                        bk.Id AS Bedekkingsklasse_Id,
                        bk.Code AS BedekkingsklasseCode,
                        bk.Naam AS BedekkingsklasseNaam,
                        bk.Omschrijving AS BedekkingsklasseOmschrijving
                    FROM GraslandWaarneming gw
                    INNER JOIN PlantWaarneming pw 
                        ON pw.GraslandWaarneming_Id = gw.Id
                    INNER JOIN Plantensoort ps 
                        ON ps.Id = pw.Plantensoort_Id
                    LEFT JOIN Soortenbeoordeling sb 
                        ON sb.Id = ps.Soortenbeoordeling_Id
                    INNER JOIN Bedekkingsklasse bk 
                        ON bk.Id = pw.Bedekkingsklasse_Id
                    WHERE gw.Id = (
                        SELECT TOP 1 Id 
                        FROM GraslandWaarneming 
                        WHERE Grasland_Id = @Grasland_Id AND YEAR(Datum) = @Jaartal
                        
                        ORDER BY Datum DESC
                    )";

            using SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Grasland_Id", graslandId);
            cmd.Parameters.AddWithValue("@Jaartal", jaartal);
            using SqlDataReader reader = cmd.ExecuteReader();

            List<PlantWaarnemingDto> plantWaarnemingDtos = new List<PlantWaarnemingDto>();
            GraslandWaarnemingDto? graslandWaarnemingDto = null;

            while (reader.Read())
            {
                int? beoordelingId = reader.IsDBNull(reader.GetOrdinal("Beoordeling_Id")) ? null : reader.GetInt32(reader.GetOrdinal("Beoordeling_Id"));
                string? beoordelingCode = reader.IsDBNull(reader.GetOrdinal("BeoordelingCode")) ? null : reader.GetString(reader.GetOrdinal("BeoordelingCode"));
                string? beoordelingNaam = reader.IsDBNull(reader.GetOrdinal("BeoordelingNaam")) ? null : reader.GetString(reader.GetOrdinal("BeoordelingNaam"));
                string? beoordelingOmschrijving = reader.IsDBNull(reader.GetOrdinal("BeoordelingOmschrijving")) ? null : reader.GetString(reader.GetOrdinal("BeoordelingOmschrijving"));
                SoortenbeoordelingDto? soortenbeoordeling = new SoortenbeoordelingDto(beoordelingId, beoordelingCode, beoordelingNaam, beoordelingOmschrijving);

                int plantId = reader.GetInt32(reader.GetOrdinal("Id"));
                string? nederlandseNaam = reader.IsDBNull(reader.GetOrdinal("NederlandseNaam")) ? null : reader.GetString(reader.GetOrdinal("NederlandseNaam"));
                string latijnseNaam = reader.GetString(reader.GetOrdinal("LatijnseNaam"));
                double? vocht = reader.IsDBNull(reader.GetOrdinal("EllenbergVocht")) ? null : reader.GetDouble(reader.GetOrdinal("EllenbergVocht"));
                double? zuurte = reader.IsDBNull(reader.GetOrdinal("EllenbergZuur")) ? null : reader.GetDouble(reader.GetOrdinal("EllenbergZuur"));
                double? stikstof = reader.IsDBNull(reader.GetOrdinal("EllenbergStikstof")) ? null : reader.GetDouble(reader.GetOrdinal("EllenbergStikstof"));
                PlantDto plantDto = new PlantDto(plantId, nederlandseNaam, latijnseNaam, vocht, zuurte, stikstof, soortenbeoordeling);

                int bedekkingsklasseId = reader.GetInt32(reader.GetOrdinal("Bedekkingsklasse_Id"));
                string bedekkingsklasseCode = reader.GetString(reader.GetOrdinal("BedekkingsklasseCode"));
                string bedekkingsklasseNaam = reader.GetString(reader.GetOrdinal("BedekkingsklasseNaam"));
                string bedekkingsklasseOmschrijving = reader.GetString(reader.GetOrdinal("BedekkingsklasseOmschrijving"));
                BedekkingsklasseDto bedekkingsklasse = new BedekkingsklasseDto(bedekkingsklasseId, bedekkingsklasseCode, bedekkingsklasseNaam, bedekkingsklasseOmschrijving);

                int? aantalHaarden = reader.IsDBNull(reader.GetOrdinal("AantalHaarden")) ? null : reader.GetInt32(reader.GetOrdinal("AantalHaarden"));
                string? opmerkingen = reader.IsDBNull(reader.GetOrdinal("Opmerkingen")) ? null : reader.GetString(reader.GetOrdinal("Opmerkingen"));
                PlantWaarnemingDto plantWaarnemingDto = new PlantWaarnemingDto(plantDto, bedekkingsklasse, aantalHaarden, opmerkingen);
                plantWaarnemingDtos.Add(plantWaarnemingDto);

                if (graslandWaarnemingDto == null)
                {
                    int graslandWaarnemingId = reader.GetInt32(reader.GetOrdinal("GraslandWaarneming_Id"));
                    DateTime graslandWaarnemingDatum = reader.GetDateTime(reader.GetOrdinal("GraslandWaarnemingDatum"));
                    graslandWaarnemingDto = new GraslandWaarnemingDto(graslandWaarnemingId, graslandWaarnemingDatum, plantWaarnemingDtos);
                }
            }
            if (graslandWaarnemingDto == null)
                throw new Exception($"Er is geen graslandwaarneming gevonden voor grasland met id {graslandId}");

            return graslandWaarnemingDto;
        }
    }
}
