using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Dtos.Locaties;

namespace GraslandenSln.Domein.Interfaces
{
    public interface ICampusReadRepository
    {
        List<CampusDto> GetAllCampussenUitDB();
    }

    public interface ICampusCUDRepository
    {
        void InsertCampus(CampusImportDto campusDto);
    }
}
