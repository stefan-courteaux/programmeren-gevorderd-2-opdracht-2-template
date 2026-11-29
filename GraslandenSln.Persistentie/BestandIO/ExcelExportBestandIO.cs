using ClosedXML.Excel;
using GraslandenSln.Domein.Dtos.Export;
using GraslandenSln.Domein.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace GraslandenSln.Persistentie.Bestand.BestandIO
{
    public class ExcelExportBestandIO : IExcelExportBestandIO
    {
        private const string SHEETNAAM = "Alle data";

        private static readonly string[] HEADERS =
        {
            "Campus",
            "Perceel",
            "Oppervlakte (m²)",
            "Beheertype",
            "Waarnemingsdatum",
            "Latijnse naam",
            "Nederlandse naam",
            "Ellenberg vocht",
            "Ellenberg zuur",
            "Ellenberg stikstof",
            "Beoordeling",
            "Bedekking",
            "Aantal haarden",
            "Opmerking"
        };

        public void SchrijfAlleDataNaarExcel(string pad, IEnumerable<ExportRijDto> rijen)
        {
            using XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet sheet = workbook.Worksheets.Add(SHEETNAAM);

            // Header
            for (int i = 0; i < HEADERS.Length; i++)
            {
                IXLCell headerCell = sheet.Cell(1, i + 1);
                headerCell.Value = HEADERS[i];
                headerCell.Style.Font.Bold = true;
                headerCell.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
            }

            // Data
            int rij = 2;
            foreach (ExportRijDto r in rijen)
            {
                sheet.Cell(rij, 1).Value = r.Campus;
                sheet.Cell(rij, 2).Value = r.Grasland;
                sheet.Cell(rij, 3).Value = r.Oppervlakte;
                sheet.Cell(rij, 4).Value = r.Beheertype.ToString();

                if (r.WaarnemingsDatum.HasValue)
                {
                    sheet.Cell(rij, 5).Value = r.WaarnemingsDatum.Value;
                    sheet.Cell(rij, 5).Style.DateFormat.Format = "yyyy-mm-dd";
                }

                sheet.Cell(rij, 6).Value = r.LatijnseNaam;
                sheet.Cell(rij, 7).Value = r.NederlandseNaam;

                if (r.EllenbergVocht.HasValue) sheet.Cell(rij, 8).Value = r.EllenbergVocht.Value;
                if (r.EllenbergZuur.HasValue) sheet.Cell(rij, 9).Value = r.EllenbergZuur.Value;
                if (r.EllenbergStikstof.HasValue) sheet.Cell(rij, 10).Value = r.EllenbergStikstof.Value;

                sheet.Cell(rij, 11).Value = r.Beoordeling;
                sheet.Cell(rij, 12).Value = r.Bedekking;

                if (r.AantalHaarden.HasValue) sheet.Cell(rij, 13).Value = r.AantalHaarden.Value;

                sheet.Cell(rij, 14).Value = r.Opmerking;

                rij++;
            }

            // Tabelweergave + autofit zodat het bestand "Excel-klaar" oogt.
            // ClosedXML vereist minstens één datarij om een tabel te maken,
            // dus alleen creëren wanneer er effectief data is.
            int laatsteRij = rij - 1;
            if (laatsteRij >= 2)
            {
                IXLRange range = sheet.Range(1, 1, laatsteRij, HEADERS.Length);
                IXLTable table = range.CreateTable("AlleDataTabel");
                table.Theme = XLTableTheme.TableStyleLight9;
            }
            sheet.Columns().AdjustToContents();

            workbook.SaveAs(pad);
        }
    }
}
