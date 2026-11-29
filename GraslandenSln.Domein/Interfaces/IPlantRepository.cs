using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Planten;

namespace GraslandenSln.Domein.Interfaces
{
    public interface IPlantReadRepository
    {
        List<PlantDto> GetAllPlanten();
    }

    public interface IPlantCUDRepository
    {
        void InsertPlant(PlantImportDto plantDto);
    }
}