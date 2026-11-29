using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.DB.BedekkingsklasseRepos
{
    public class BedekkingsklasseRepoDBRead
    {
        private readonly string _connectionString;

        public BedekkingsklasseRepoDBRead(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static int? GetBedekkingsklasseById(SqlConnection connection, SqlTransaction transaction, PlantWaarnemingImportDto plantWaarnemingDto)
        {
            int? bedekkingsklasseId = null;
            string zoekBedekkingsklasseIdQuery = @"
                SELECT Id FROM Bedekkingsklasse
                WHERE Code = @Code;";

            using SqlCommand zoekBedekkingsklasseCommand = new SqlCommand(zoekBedekkingsklasseIdQuery, connection, transaction);

            zoekBedekkingsklasseCommand.Parameters.AddWithValue("@Code", plantWaarnemingDto.BedekkingsklasseDto.Code);
            var bedekkingsklasseIdResult = zoekBedekkingsklasseCommand.ExecuteScalar();

            if (bedekkingsklasseIdResult != null)
                bedekkingsklasseId = Convert.ToInt32(bedekkingsklasseIdResult);
            else
                throw new Exception($"Bedekkingsklasse met code '{plantWaarnemingDto.BedekkingsklasseDto.Code}' bestaat niet");

            return bedekkingsklasseId;
        }
    }
}