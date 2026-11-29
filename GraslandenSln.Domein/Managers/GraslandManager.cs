using System;
using System.Collections.Generic;
using System.Text;
using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Enums;
using GraslandenSln.Domein.Interfaces;

namespace GraslandenSln.Domein.Managers
{
    public class GraslandManager
    {
        private readonly IGraslandReadRepository _graslandReadRepository;
        private readonly IGraslandCUDRepository _graslandCUDRepository;
        private readonly IDataImportService? _dataImportService;

        public GraslandManager(IGraslandReadRepository graslandReadRepository, IGraslandCUDRepository graslandCUDRepository, IDataImportService dataImportService)
        {
            _graslandReadRepository = graslandReadRepository;
            _graslandCUDRepository = graslandCUDRepository;
            _dataImportService = dataImportService;
        }

        public GraslandManager(IGraslandReadRepository graslandReadRepository, IGraslandCUDRepository graslandCUDRepository)
        {
            _graslandReadRepository = graslandReadRepository;
            _graslandCUDRepository = graslandCUDRepository;
        }

        public List<GraslandImportDto> GetAllGraslanden()
        {
            return _dataImportService?.GetAllImportData().Graslanden ?? new List<GraslandImportDto>();
        }

        public List<GraslandDto> GetAllGraslandenUitDB()
        {
            return _graslandReadRepository.GetAllGraslandenUitDB();
        }

        public List<GraslandDto> GetGraslandenByCampusId(CampusDto campusDto)
        {
            return _graslandReadRepository.GetGraslandenByCampusId(campusDto);
        }

        public void InsertGrasland(GraslandImportDto graslandDto)
        {
            _graslandCUDRepository.InsertGrasland(graslandDto);
        }

        public void UpdateGraslandBeheertype(int graslandId, Beheertypes nieuwBeheertype)
        {
            _graslandCUDRepository.UpdateGraslandBeheertype(graslandId, nieuwBeheertype);
        }

        public int GetGraslandCountByCampusId(int campusId)
        {
            return _graslandReadRepository.GetGraslandCountByCampusId(campusId);
        }
    }
}
