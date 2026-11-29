using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using GraslandenSln.Persistentie.DB.BedekkingsklasseRepos;
using GraslandenSln.Persistentie.DB.GraslandRepos;
using GraslandenSln.Persistentie.DB.PlantRepos;
using GraslandenSln.Persistentie.DB.WaarnemingRepos;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GraslandenSln.Persistentie.DB.GraslandWaarnemingRepos
{
    public class GraslandWaarnemingRepoDBCUD : IGraslandWaarnemingCUDRepository
    {
        private readonly string _connectionString;

        public GraslandWaarnemingRepoDBCUD(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void InsertGraslandWaarnemingVanuitUI(GraslandWaarnemingDto waarneming, int graslandId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // 1. GraslandWaarneming toevoegen en het nieuwe ID ophalen
                string insertGraslandWaarnemingQuery = @"
                        INSERT INTO GraslandWaarneming (Grasland_Id, Datum)
                        OUTPUT INSERTED.Id
                        VALUES (@Grasland_Id, @Datum);";

                using SqlCommand command = new SqlCommand(insertGraslandWaarnemingQuery, connection, transaction);
                command.Parameters.AddWithValue("@Grasland_Id", graslandId);
                command.Parameters.AddWithValue("@Datum", waarneming.Datum.Date);

                int graslandWaarnemingId = Convert.ToInt32(command.ExecuteScalar());

                // 2. Loop over alle plantwaarnemingen en sla ze op
                foreach (PlantWaarnemingDto plantWaarneming in waarneming.PlantWaarnemingenDtos)
                {
                    InsertPlantWaarnemingVanuitUI(connection, transaction, graslandWaarnemingId, plantWaarneming);
                }

                // 3. Alles in één keer definitief opslaan in de DB
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private void InsertPlantWaarnemingVanuitUI(SqlConnection connection, SqlTransaction transaction, int graslandWaarnemingId, PlantWaarnemingDto plantWaarnemingDto)
        {
            string insertPlantWaarnemingQuery = @"
                    INSERT INTO PlantWaarneming
                    (
                        GraslandWaarneming_Id,
                        Plantensoort_Id,
                        Bedekkingsklasse_Id,
                        AantalHaarden,
                        Opmerkingen
                    )
                    VALUES
                    (
                        @GraslandWaarneming_Id,
                        @Plantensoort_Id,
                        @Bedekkingsklasse_Id,
                        @AantalHaarden,
                        @Opmerkingen
                    );";

            using SqlCommand command = new SqlCommand(insertPlantWaarnemingQuery, connection, transaction);

            command.Parameters.AddWithValue("@GraslandWaarneming_Id", graslandWaarnemingId);

            // Data uit jouw DTO's halen (PlantDto.Id en BedekkingsklasseDto.Id)
            command.Parameters.AddWithValue("@Plantensoort_Id", plantWaarnemingDto.PlantDto.Id);
            command.Parameters.AddWithValue("@Bedekkingsklasse_Id", plantWaarnemingDto.BedekkingsklasseDto.Id);

            // Optionele velden (kunnen null zijn)
            command.Parameters.AddWithValue("@AantalHaarden", plantWaarnemingDto.AantalHaarden == null ? DBNull.Value : plantWaarnemingDto.AantalHaarden);
            command.Parameters.AddWithValue("@Opmerkingen", string.IsNullOrWhiteSpace(plantWaarnemingDto.Opmerking) ? DBNull.Value : plantWaarnemingDto.Opmerking);

            command.ExecuteNonQuery();
        }

        public void InsertGraslandWaarneming(GraslandWaarnemingImportDto graslandWaarnemingImportDto)
        {
            GraslandRepoDBRead graslandRepoDBRead = new GraslandRepoDBRead(_connectionString);

            using SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                List<GraslandDto> graslanden = graslandRepoDBRead.GetAllGraslandenUitDB();

                int? graslandId = graslanden.FirstOrDefault(g => g.Naam == graslandWaarnemingImportDto.GraslandNaam)?.Id;

                string insertGraslandWaarnemingQuery = @"
                    INSERT INTO GraslandWaarneming (Grasland_Id, Datum)
                    OUTPUT INSERTED.Id
                    VALUES (@Grasland_Id, @Datum);";

                using SqlCommand command = new SqlCommand(insertGraslandWaarnemingQuery, connection, transaction);

                // Hardcoded datum voor eerste inventarisatie
                //DateTime datum = new DateTime(2023, 5, 5);

                command.Parameters.AddWithValue("@Grasland_Id", graslandId);
                command.Parameters.AddWithValue("@Datum", graslandWaarnemingImportDto.Datum.Date);

                int graslandWaarnemingId = Convert.ToInt32(command.ExecuteScalar());

                foreach (PlantWaarnemingImportDto plantWaarnemingImportDto in graslandWaarnemingImportDto.PlantWaarnemingenDtos)
                {
                    InsertPlantWaarneming(connection, transaction, graslandWaarnemingId, plantWaarnemingImportDto);
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private void InsertPlantWaarneming(SqlConnection connection, SqlTransaction transaction, int? graslandWaarnemingId, PlantWaarnemingImportDto plantWaarnemingDto)
        {
            string insertPlantWaarnemingQuery = @"
                INSERT INTO PlantWaarneming
                (
                    GraslandWaarneming_Id,
                    Plantensoort_Id,
                    Bedekkingsklasse_Id,
                    AantalHaarden,
                    Opmerkingen
                )
                VALUES
                (
                    @GraslandWaarneming_Id,
                    @Plantensoort_Id,
                    @Bedekkingsklasse_Id,
                    @AantalHaarden,
                    @Opmerkingen
                );";

            using SqlCommand insertPlantWaarnemingCommand = new SqlCommand(insertPlantWaarnemingQuery, connection, transaction);

            int? plantensoortId = PlantRepoDBRead.GetPlantensoortById(connection, transaction, plantWaarnemingDto);

            int? bedekkingsklasseId = BedekkingsklasseRepoDBRead.GetBedekkingsklasseById(connection, transaction, plantWaarnemingDto);

            insertPlantWaarnemingCommand.Parameters.AddWithValue("@GraslandWaarneming_Id", graslandWaarnemingId);
            insertPlantWaarnemingCommand.Parameters.AddWithValue("@Plantensoort_Id", plantensoortId);
            insertPlantWaarnemingCommand.Parameters.AddWithValue("@Bedekkingsklasse_Id", bedekkingsklasseId);
            insertPlantWaarnemingCommand.Parameters.AddWithValue("@AantalHaarden",
            plantWaarnemingDto.AantalHaarden == -1 ? DBNull.Value : plantWaarnemingDto.AantalHaarden);
            insertPlantWaarnemingCommand.Parameters.AddWithValue("@Opmerkingen",
            string.IsNullOrWhiteSpace(plantWaarnemingDto.Opmerking) ? DBNull.Value : plantWaarnemingDto.Opmerking);

            insertPlantWaarnemingCommand.ExecuteNonQuery();
        }
    }
}
