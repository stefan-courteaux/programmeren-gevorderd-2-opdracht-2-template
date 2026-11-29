using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Persistentie.Bestand.BestandIO
{
    public class VertaalBestandIO
    {
        public static Dictionary<string, string> LeesVertalingen()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Dictionary<string, string> vertalingen = new();
            string filePath = @"vertaallijst Latijn Nederlands.xlsx";

            using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
            {
                int rowIndex = 0;

                while (reader.Read())
                {
                    rowIndex++;

                    // Rij 1 overslaan (headers)
                    if (rowIndex == 1)
                        continue;

                    string? latijn = reader.GetValue(0)?.ToString();
                    string? nederlands = reader.GetValue(1)?.ToString();

                    if (string.IsNullOrWhiteSpace(latijn) || string.IsNullOrWhiteSpace(nederlands))
                        continue;

                    if (!vertalingen.ContainsKey(latijn))
                        vertalingen.Add(latijn, nederlands);
                }
            }
            return vertalingen;
        }
    }
}
