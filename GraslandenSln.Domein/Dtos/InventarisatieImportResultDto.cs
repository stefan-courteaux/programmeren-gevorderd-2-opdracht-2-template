using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Dtos
{
    // Deze DTO bevat de resultaten van het inlezen van een inventarisatiebestand, inclusief de graslanden, planten en waarnemingen.
    public class InventarisatieImportResultDto
    {
        public List<GraslandImportDto> Graslanden { get; set; } = new();
        public List<PlantImportDto> Planten { get; set; } = new();
        public List<GraslandWaarnemingImportDto> GraslandWaarnemingen { get; set; } = new();
    }   
}
