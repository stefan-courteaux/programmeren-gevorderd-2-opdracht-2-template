using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Enums;

namespace GraslandenSln.Domein.Dtos.Locaties
{
    public record GraslandImportDto(string Naam, double Oppervlakte, Beheertypes Beheertype);

    public record GraslandDto(int Id, string Naam, double Oppervlakte, Beheertypes Beheertype);
}
