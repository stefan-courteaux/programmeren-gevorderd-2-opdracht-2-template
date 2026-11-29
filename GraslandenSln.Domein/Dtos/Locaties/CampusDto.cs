using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Dtos.Locaties
{
    public record CampusImportDto(string Naam);

    public record CampusDto(int Id, string Naam);
}
