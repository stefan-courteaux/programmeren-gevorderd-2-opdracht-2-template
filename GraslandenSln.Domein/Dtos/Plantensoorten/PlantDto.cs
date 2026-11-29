using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Models.Planten;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Dtos.Planten
{
    public class PlantImportDto
    {
        public string NederlandseNaam { get; set; } = "";
        public string LatijnseNaam { get; set; } = "";
        public double? EllenbergVocht { get; set; } = 0;
        public double? EllenbergZuur { get; set; } = 0;
        public double? EllenbergStikstof { get; set; } = 0;
        public SoortenbeoordelingImportDto? Soortenbeoordeling { get; set; } = null;
    }

    public record PlantDto(
        int Id,
        string? NederlandseNaam,
        string LatijnseNaam,
        double? EllenbergVocht,
        double? EllenbergZuur,
        double? EllenbergStikstof,
        SoortenbeoordelingDto? Soortenbeoordeling
    )
    {
        //TODO: deze weergave logica hoort niet  in de DTO, maar in de presentatie laag. -> Verplaatsen naar een ViewModel???
        public string BeoordelingWeergave => Soortenbeoordeling == null ? $"N/A" : Soortenbeoordeling.Code;
        public string VochtWeergave => EllenbergVocht == null ? $"N/A" : EllenbergVocht.ToString();
        public string ZuurWeergave => EllenbergZuur == null ? $"N/A" : EllenbergZuur.ToString();
        public string StikstofWeergave => EllenbergStikstof == null ? $"N/A" : EllenbergStikstof.ToString();
    }
}
