using GraslandenSln.Domein.Enums;
using System;

namespace GraslandenSln.Domein.Dtos.Export
{
    public record ExportRijDto(
        string Campus,
        string Grasland,
        double Oppervlakte,
        Beheertypes Beheertype,
        DateTime? WaarnemingsDatum,
        string? LatijnseNaam,
        string? NederlandseNaam,
        double? EllenbergVocht,
        double? EllenbergZuur,
        double? EllenbergStikstof,
        string? Beoordeling,
        string? Bedekking,
        int? AantalHaarden,
        string? Opmerking
    );
}
