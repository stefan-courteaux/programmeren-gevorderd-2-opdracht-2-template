using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Dtos.Waarnemingen
{
    public record GraslandWaarnemingImportDto(DateTime Datum, List<PlantWaarnemingImportDto> PlantWaarnemingenDtos, string GraslandNaam);

    public record GraslandWaarnemingDto(int Id, DateTime Datum, List<PlantWaarnemingDto> PlantWaarnemingenDtos);
}
