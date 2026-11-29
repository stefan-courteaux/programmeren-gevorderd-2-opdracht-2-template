using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.PlantRepos
{
    public class PlantRepoDBCUD : IPlantCUDRepository
    {
        private readonly string _connectionString;

        public PlantRepoDBCUD(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void InsertPlant(PlantImportDto plantDto)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int? beoordelingId = null;
                        SoortenbeoordelingImportDto? beoordeling = plantDto.Soortenbeoordeling;

                        if (beoordeling != null)
                        {
                            // Zoek bestaande beoordeling op basis van unieke Code
                            string zoekBeoordelingQuery = @"
                                SELECT Id 
                                FROM Soortenbeoordeling 
                                WHERE Code = @Code";

                            using (SqlCommand selectCommand = new SqlCommand(zoekBeoordelingQuery, connection, transaction))
                            {
                                selectCommand.Parameters.AddWithValue("@Code", beoordeling.Code);
                                var result = selectCommand.ExecuteScalar();

                                if (result != null)
                                    beoordelingId = Convert.ToInt32(result);
                                else
                                    throw new Exception($"Beoordeling met code {beoordeling.Code} bestaat niet.");
                            }
                        }

                        // Plant invoegen met FK naar beoordeling
                        string insertPlantQuery = @"
                            INSERT INTO Plantensoort
                            (
                                NederlandseNaam,
                                LatijnseNaam,
                                EllenbergVocht,
                                EllenbergZuur,
                                EllenbergStikstof,
                                Soortenbeoordeling_Id
                            )
                            VALUES
                            (
                                @NederlandseNaam,
                                @LatijnseNaam,
                                @EllenbergVocht,
                                @EllenbergZuur,
                                @EllenbergStikstof,
                                @Soortenbeoordeling_Id
                            )";

                        using (SqlCommand command = new SqlCommand(insertPlantQuery, connection, transaction))
                        {
                            if (!string.IsNullOrWhiteSpace(plantDto.NederlandseNaam))
                                command.Parameters.AddWithValue("@NederlandseNaam", plantDto.NederlandseNaam);
                            else
                                command.Parameters.AddWithValue("@NederlandseNaam", DBNull.Value);

                            command.Parameters.AddWithValue("@LatijnseNaam", plantDto.LatijnseNaam);

                            if (plantDto.EllenbergVocht.HasValue)
                                command.Parameters.AddWithValue("@EllenbergVocht", plantDto.EllenbergVocht);
                            else
                                command.Parameters.AddWithValue("@EllenbergVocht", DBNull.Value);

                            if (plantDto.EllenbergZuur.HasValue)
                                command.Parameters.AddWithValue("@EllenbergZuur", plantDto.EllenbergZuur);
                            else
                                command.Parameters.AddWithValue("@EllenbergZuur", DBNull.Value);

                            if (plantDto.EllenbergStikstof.HasValue)
                                command.Parameters.AddWithValue("@EllenbergStikstof", plantDto.EllenbergStikstof);
                            else
                                command.Parameters.AddWithValue("@EllenbergStikstof", DBNull.Value);

                            if (beoordelingId.HasValue)
                                command.Parameters.AddWithValue("@Soortenbeoordeling_Id", beoordelingId.Value);
                            else
                                command.Parameters.AddWithValue("@Soortenbeoordeling_Id", DBNull.Value);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
