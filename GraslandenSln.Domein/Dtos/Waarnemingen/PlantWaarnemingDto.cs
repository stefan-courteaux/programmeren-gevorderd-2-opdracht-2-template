using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Models.Waarnemingen;

namespace GraslandenSln.Domein.Dtos.Waarnemingen
{
    public record PlantWaarnemingImportDto(
        PlantImportDto PlantDto, 
        BedekkingsklasseImportDto BedekkingsklasseDto, 
        int AantalHaarden = -1, 
        string Waarnemingsnaam = "", 
        string Opmerking = ""
    );

    public record PlantWaarnemingDto(   
        PlantDto PlantDto,
        BedekkingsklasseDto BedekkingsklasseDto,
        int? AantalHaarden = null,
        string? Opmerking = null
    )
    {
        public string BedekkingWeergave =>
            BedekkingsklasseDto.Code == "#H" && AantalHaarden.HasValue? $"H{AantalHaarden}": BedekkingsklasseDto.Code;
    }
}
