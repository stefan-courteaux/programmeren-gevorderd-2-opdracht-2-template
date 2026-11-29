using ExcelDataReader;
using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Enums;
using GraslandenSln.Domein.Models.Planten;
using GraslandenSln.Persistentie.Bestand.Repositories;
using Raffinert.FuzzySharp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace GraslandenSln.Persistentie.Bestand.BestandIO
{
    public class InventarisatieBestandIO
    {
        private const string FILEPATH = @"Inventarisatie_HOGENT-graslanden.xlsx";
        private const string INCONSISTENTIESLOG = "BeoordelingInconsistenties.txt";
        private const int STARTKOLOM = 1;
        private const int KOLOMSPRONG = 6;
        private const int STARTRIJPLANTEN = 11;
        private const int BEDDEKKINGOFFSET = 1;
        private const int BEOORDELINGOFFSET = 5;

        public static InventarisatieImportResultDto LeesBestand(DataImportService dataImportService)
        {
            InventarisatieImportResultDto result = new InventarisatieImportResultDto();
            result.Planten = dataImportService.PlantDtos;

            Dictionary<string, List<(string grasland, int kolom, int rij, string code)>> plantHistoriek = new();

            // Nodig voor correcte werkingen van oudere excel bestanden.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using FileStream stream = File.Open(FILEPATH, FileMode.Open, FileAccess.Read);
            using IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream);

            DataSet dataSet = reader.AsDataSet();

            foreach (DataTable sheet in dataSet.Tables)
            {
                LeesSheet(sheet, dataImportService, result, plantHistoriek);
            }

            LogBeoordelingInconsistenties(INCONSISTENTIESLOG, plantHistoriek);

            return result;
        }

        private static void LeesSheet(DataTable sheet, DataImportService dataImportService, InventarisatieImportResultDto result,
                                      Dictionary<string, List<(string grasland, int kolom, int rij, string code)>> plantHistoriek)
        {
            List<string> plantNamen = new();

            foreach (PlantImportDto plantDto in dataImportService.PlantDtos)
            {
                plantNamen.Add(plantDto.LatijnseNaam);
            }

            // Door de kolommen doorlopen
            for (int kolom = STARTKOLOM; kolom < sheet.Columns.Count; kolom += KOLOMSPRONG)
            {
                List<PlantWaarnemingImportDto> plantWaarnemingDtos = new();
                //Grasland mappen
                GraslandImportDto? graslandDto = MapGrasland(sheet, kolom);
                if (graslandDto == null)
                    break;

                result.Graslanden.Add(graslandDto);

                for (int rij = STARTRIJPLANTEN; rij < sheet.Rows.Count; rij++)
                {
                    string? plantnaam = sheet.Rows[rij][kolom]?.ToString();
                    if (string.IsNullOrEmpty(plantnaam))
                        break;

                    PlantImportDto? bestMatchPlantDto = ZoekBestMatchPlant(plantnaam, plantNamen, dataImportService);
                    if (bestMatchPlantDto == null)
                        continue;

                    // Soortenbeoordeling mappen
                    SoortenbeoordelingImportDto? soortenBeoordelingDto = MapSoortenBeoordeling(sheet, rij, kolom, dataImportService);
                    if (soortenBeoordelingDto == null)
                        continue;

                    bestMatchPlantDto.Soortenbeoordeling = soortenBeoordelingDto;

                    // Bedekkingsklasse mappen
                    var bedekkingsklasseResult = MapBedekkingsklasse(sheet, rij, kolom, dataImportService);
                    if (bedekkingsklasseResult == null)
                        continue;
                    BedekkingsklasseImportDto nieuweBedekkingsklasseDto = bedekkingsklasseResult.Value.dto;
                    int aantalHaarden = bedekkingsklasseResult.Value.aantalHaarden;

                    PlantWaarnemingImportDto plantWaarnemingDto = new PlantWaarnemingImportDto(bestMatchPlantDto, nieuweBedekkingsklasseDto, aantalHaarden, plantnaam);
                    plantWaarnemingDtos.Add(plantWaarnemingDto);

                    BewaarPlanthistoriek(plantHistoriek, kolom, rij, graslandDto.Naam, bestMatchPlantDto, soortenBeoordelingDto);
                }

                GraslandWaarnemingImportDto graslandWaarnemingDto = new GraslandWaarnemingImportDto(DateTime.Today, plantWaarnemingDtos, graslandDto.Naam);
                result.GraslandWaarnemingen.Add(graslandWaarnemingDto);               

                Console.WriteLine($"Namen checken in grasland {graslandDto.Naam}.");
            }
        }

        private static (BedekkingsklasseImportDto dto, int aantalHaarden)? MapBedekkingsklasse(DataTable sheet, int rij, int kolom, DataImportService dataImportService)
        {
            string? bedekkingsklasseCode = sheet.Rows[rij][kolom + BEDDEKKINGOFFSET]?.ToString();
            if (string.IsNullOrWhiteSpace(bedekkingsklasseCode))
                return null;

            int aantalHaarden = -1;

            if (bedekkingsklasseCode.Contains('H'))
            {
                int.TryParse(bedekkingsklasseCode.Replace("H", ""), out aantalHaarden);
                bedekkingsklasseCode = "#H";
            }

            BedekkingsklasseImportDto? bedekkingsklasseDto = dataImportService.BedekkingsklasseDtos.FirstOrDefault(bk => bk.Code == bedekkingsklasseCode);

            if (bedekkingsklasseDto == null)
                return null;

            return (bedekkingsklasseDto, aantalHaarden);
        }

        private static GraslandImportDto? MapGrasland(DataTable sheet, int kolom)
        {
            string? graslandnaam = sheet.Rows[0][kolom]?.ToString();

            if (string.IsNullOrEmpty(graslandnaam))
                return null;

            // Indien de graslandnaam geen cijfer bevat, is dit geen grasland.
            if (!graslandnaam.Any(Char.IsDigit))
                return null;

            if (!double.TryParse(sheet.Rows[1][kolom]?.ToString(), out double oppervlakte))
                throw new NotImplementedException();

            if (!Enum.TryParse<Beheertypes>(sheet.Rows[2][kolom]?.ToString(), out Beheertypes beheertype))
                throw new NotImplementedException();

            return new GraslandImportDto(graslandnaam, oppervlakte, beheertype);
        }

        private static PlantImportDto? ZoekBestMatchPlant(string plantnaam, List<string> plantNamen, DataImportService dataImportService)
        {
            // Zoeken voor exacte match (case-insensitive)
            var exacteMatch = dataImportService.PlantDtos.FirstOrDefault(p => p.LatijnseNaam.Equals(plantnaam, StringComparison.OrdinalIgnoreCase));
            if (exacteMatch != null)
                return exacteMatch;

            // Fuzzy matching gebruiken als er geen exacte match is
            var bestMatchNaam = Process.ExtractOne(plantnaam, plantNamen);
            if (bestMatchNaam != null && bestMatchNaam.Score > 90)
            {
                return dataImportService.PlantDtos
                    .FirstOrDefault(p => p.LatijnseNaam == bestMatchNaam.Value);
            }

            return null;
        }

        private static SoortenbeoordelingImportDto? MapSoortenBeoordeling(DataTable sheet, int rij, int kolom, DataImportService dataImportService)
        {
            string? beoordelingsCode = sheet.Rows[rij][kolom + BEOORDELINGOFFSET]?.ToString();

            if (string.IsNullOrWhiteSpace(beoordelingsCode))
                return null;

            return dataImportService.SoortenbeoordelingDtos.FirstOrDefault(sb => sb.Code == beoordelingsCode);
        }

        private static void BewaarPlanthistoriek(Dictionary<string, List<(string grasland, int kolom, int rij, string code)>> plantHistoriek, int kolom, int rij, string graslandnaam, PlantImportDto bestMatchPlantDto, SoortenbeoordelingImportDto nieuweBeoordeling)
        {
            string plantKey = bestMatchPlantDto.LatijnseNaam;

            if (!plantHistoriek.ContainsKey(plantKey))
                plantHistoriek[plantKey] = new();

            plantHistoriek[plantKey].Add((
                graslandnaam,
                kolom,
                rij + 1,
                nieuweBeoordeling.Code
            ));
        }

        private static void LogBeoordelingInconsistenties(string pad, Dictionary<string, List<(string grasland, int kolom, int rij, string code)>> plantHistoriek)
        {
            List<string> output = new();

            foreach (var plant in plantHistoriek)
            {
                List<string> uniekeCodes = plant.Value
                    .Select(x => x.code)
                    .Distinct()
                    .ToList();

                if (uniekeCodes.Count > 1)
                {
                    output.Add($"Plant: {plant.Key}");

                    foreach (var entry in plant.Value)
                    {
                        output.Add(
                            $"  - {entry.grasland} | kolom {entry.kolom}, rij {entry.rij}, waarde: {entry.code}"
                        );
                    }

                    output.Add("");
                }
            }
            File.WriteAllLines(pad, output);
        }
    }
}
