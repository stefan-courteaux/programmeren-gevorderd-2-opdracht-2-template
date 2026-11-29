using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ExcelDataReader;
using GraslandenSln.Domein.Dtos.Planten;

namespace GraslandenSln.Persistentie.Bestand.BestandIO
{
    public class EllenbergBestandIO
    {
        public static List<PlantImportDto> LeesBestand()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            string filePath = @"Indicator_values_Tichy_et_al 2022-11-29_ellenbergwaarden.xlsx";

            List<PlantImportDto> plantDtos = LeesPlanten(filePath);

            return plantDtos;   
        }

        public static List<PlantImportDto> LeesPlanten(string filePath)
        {
            List<PlantImportDto> plantDtos = new List<PlantImportDto>();

            using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
            {
                do
                {
                    if (reader.Name != "Tab-IVs-Tichy-et-al2022")
                        continue;

                    int rowIndex = 0;

                    while (reader.Read())
                    {
                        rowIndex++;

                        // Rij 1 en 2 overslaan (headers)
                        if (rowIndex <= 2)
                            continue;

                        string? naam = reader.GetValue(1)?.ToString();
                        if (string.IsNullOrWhiteSpace(naam))
                            continue;

                        double? vocht = ParseDouble(reader.GetValue(4));
                        double? stikstof = ParseDouble(reader.GetValue(6));
                        double? zuurtegraad = ParseDouble(reader.GetValue(7));

                        plantDtos.Add(new PlantImportDto
                        {
                            LatijnseNaam = naam,
                            EllenbergVocht = vocht,
                            EllenbergStikstof = stikstof,
                            EllenbergZuur = zuurtegraad,
                        });
                    }

                } while (reader.NextResult());
            }
            return plantDtos;
        }

        static double? ParseDouble(object value)
        {
            if (value == null)
                return null;

            string? s = value.ToString();

            if (s == "NA" || s == "x" || string.IsNullOrWhiteSpace(s))
                return null;

            if (double.TryParse(s, NumberStyles.Any, new CultureInfo("nl-BE"), out double d))
                return d;

            return null;
        }
    }
}