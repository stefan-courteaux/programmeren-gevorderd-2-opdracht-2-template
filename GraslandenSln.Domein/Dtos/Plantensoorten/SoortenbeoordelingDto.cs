using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Dtos.Planten
{
    public record SoortenbeoordelingImportDto(string Code, string Naam, string Omschrijving);

    public record SoortenbeoordelingDto(int? Id, string? Code, string? Naam, string? Omschrijving);
}
