using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Interfaces
{
    public interface IGraslandWaarnemingReadRepository
    {
        List<GraslandWaarnemingDto> GetAllGraslandWaarnemingen();
        GraslandWaarnemingDto GetGraslandWaarnemingByGraslandId(int graslandId,int jaartal);
        List<DateTime> GetDatumsByGraslandId(int graslandId);
        List<BedekkingsklasseDto> GetAllBedekkingsklassesUitDB();
    }

    public interface IGraslandWaarnemingCUDRepository
    {
        void InsertGraslandWaarneming(GraslandWaarnemingImportDto graslandWaarnemingDto);

        void InsertGraslandWaarnemingVanuitUI(GraslandWaarnemingDto waarneming, int graslandId);
    }
}
