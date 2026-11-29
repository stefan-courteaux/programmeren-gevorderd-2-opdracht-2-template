using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Dtos.Waarnemingen
{
    public record BedekkingsklasseImportDto(string Code, string Naam, string Omschrijving);

    public record BedekkingsklasseDto(int Id, string Code, string Naam, string Omschrijving);
}
