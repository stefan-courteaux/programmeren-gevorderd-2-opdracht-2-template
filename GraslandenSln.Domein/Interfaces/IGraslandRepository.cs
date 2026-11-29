using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Enums;

namespace GraslandenSln.Domein.Interfaces
{
    public interface IGraslandReadRepository
    {
        List<GraslandDto> GetAllGraslandenUitDB();

        List<GraslandDto> GetGraslandenByCampusId(CampusDto campusDto);

        int GetGraslandCountByCampusId(int campusId);
    }

    public interface IGraslandCUDRepository
    {
        void InsertGrasland(GraslandImportDto graslandDto);

        void UpdateGraslandBeheertype(int graslandId, Beheertypes nieuwBeheertype);
    }
}
