using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Managers
{
    public class GraslandWaarnemingManager
    {
        private readonly IGraslandWaarnemingReadRepository _graslandWaarnemingReadRepository;
        private readonly IGraslandWaarnemingCUDRepository _graslandWaarnemingCUDRepository;
        private readonly IDataImportService _dataImportService;

        public GraslandWaarnemingManager(IGraslandWaarnemingReadRepository graslandWaarnemingReadRepository, IGraslandWaarnemingCUDRepository graslandWaarnemingCUDRepository, IDataImportService dataImportService)
        {
            _graslandWaarnemingReadRepository = graslandWaarnemingReadRepository;
            _graslandWaarnemingCUDRepository = graslandWaarnemingCUDRepository;
            _dataImportService = dataImportService;
        }
        public GraslandWaarnemingManager(IGraslandWaarnemingReadRepository graslandWaarnemingReadRepository, IGraslandWaarnemingCUDRepository graslandWaarnemingCUDRepository)
        {
            _graslandWaarnemingReadRepository = graslandWaarnemingReadRepository;
            _graslandWaarnemingCUDRepository = graslandWaarnemingCUDRepository;
        }

        public List<GraslandWaarnemingImportDto> GetAllGraslandWaarnemingen()
        {
            return _dataImportService.GetAllImportData().GraslandWaarnemingen;
        }

        public GraslandWaarnemingDto GetGraslandWaarnemingByGraslandId(int graslandId,int jaartal)
        {
            return _graslandWaarnemingReadRepository.GetGraslandWaarnemingByGraslandId(graslandId,jaartal);
        }

        public void InsertGraslandWaarneming(GraslandWaarnemingImportDto graslandWaarnemingDto)
        {
            _graslandWaarnemingCUDRepository.InsertGraslandWaarneming(graslandWaarnemingDto);
        }

        public void InsertGraslandWaarnemingVanuitUI(GraslandWaarnemingDto waarneming, int graslandId)
        {
            _graslandWaarnemingCUDRepository.InsertGraslandWaarnemingVanuitUI(waarneming, graslandId);
        }

        public List<DateTime> GetDatumsByGraslandId(int graslandId)
        {
            return _graslandWaarnemingReadRepository.GetDatumsByGraslandId(graslandId);
        }

        public List<BedekkingsklasseDto> GetAllBedekkingsklassesUitDB()
        {
            return _graslandWaarnemingReadRepository.GetAllBedekkingsklassesUitDB();
        }
    }
}
