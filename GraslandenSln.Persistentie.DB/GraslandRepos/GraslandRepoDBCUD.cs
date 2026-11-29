using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Enums;
using GraslandenSln.Domein.Interfaces;
using Microsoft.Data.SqlClient;

namespace GraslandenSln.Persistentie.DB.GraslandRepos
{
    public class GraslandRepoDBCUD : IGraslandCUDRepository
    {
        private readonly string _connectionString;

        public GraslandRepoDBCUD(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void InsertGrasland(GraslandImportDto graslandDto)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                int? campusId = null;

                if (!string.IsNullOrWhiteSpace(graslandDto.Naam) && graslandDto.Naam.Length >= 3)
                {
                    string prefix = graslandDto.Naam.Substring(0, 3).ToUpper();
                    string selectCampusQuery = @"
                        SELECT TOP 1 Id
                        FROM Campus
                        WHERE LEFT(Naam, 3) = @Prefix";

                    using SqlCommand selectCommand = new SqlCommand(selectCampusQuery, connection, transaction);

                    selectCommand.Parameters.AddWithValue("@Prefix", prefix);

                    var result = selectCommand.ExecuteScalar();

                    if (result != null)
                    {
                        campusId = Convert.ToInt32(result);
                    }
                }

                string insertGraslandQuery = @"
                    INSERT INTO Grasland
                    (
                        Code,
                        Oppervlakte,
                        Typebeheer,
                        Campus_Id
                    )
                    VALUES
                    (
                        @Code,
                        @Oppervlakte,
                        @Typebeheer,
                        @Campus_Id
                    )";

                using SqlCommand command = new SqlCommand(insertGraslandQuery, connection, transaction);

                command.Parameters.AddWithValue("@Code", graslandDto.Naam);
                command.Parameters.AddWithValue("@Oppervlakte", graslandDto.Oppervlakte);
                command.Parameters.AddWithValue("@Typebeheer", graslandDto.Beheertype);
                command.Parameters.AddWithValue("@Campus_Id", campusId);
                command.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void UpdateGraslandBeheertype(int graslandId, Beheertypes nieuwBeheertype)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            string updateQuery = @"
                UPDATE Grasland
                SET Typebeheer = @NieuwBeheertype
                WHERE Id = @GraslandId";
            using SqlCommand command = new SqlCommand(updateQuery, connection);
            command.Parameters.AddWithValue("@NieuwBeheertype", nieuwBeheertype);
            command.Parameters.AddWithValue("@GraslandId", graslandId);
            connection.Open();
            command.ExecuteNonQuery();
        }
    }
}

