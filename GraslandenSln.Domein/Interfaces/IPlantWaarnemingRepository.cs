using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Models;

namespace GraslandenSln.Domein.Interfaces
{
    public interface IPlantWaarnemingReadRepository
    {
        List<PlantWaarnemingImportDto> GetAllPlantWaarnemingenUitDB();
    }

    public interface IPlantWaarnemingCUDRepository
    {

    }
}
