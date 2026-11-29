using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Planten;
using GraslandenSln.Domein.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Managers
{
    public class PlantManager
    {
        private readonly IPlantReadRepository _plantReadRepository;
        private readonly IPlantCUDRepository _plantCUDRepository;
        private readonly IDataImportService _dataImportService;

        public PlantManager(IPlantReadRepository plantReadRepository, IPlantCUDRepository plantCUDRepository, IDataImportService dataImportService)
        {
            _plantReadRepository = plantReadRepository;
            _plantCUDRepository = plantCUDRepository;
            _dataImportService = dataImportService;
        }

        public PlantManager(IPlantCUDRepository plantCUDRepository, IDataImportService dataImportService)
        {
            _plantCUDRepository = plantCUDRepository;
            _dataImportService = dataImportService;
        }
        
        public PlantManager(IPlantReadRepository plantReadRepository, IPlantCUDRepository plantCUDRepository)
        {
            _plantReadRepository = plantReadRepository;
            _plantCUDRepository = plantCUDRepository;
        }

        public PlantManager(IDataImportService dataImportService)
        {
            _dataImportService = dataImportService;
        }

        public void InsertPlant(PlantImportDto plantDto)
        {
            _plantCUDRepository.InsertPlant(plantDto);
        }

        public List<PlantImportDto> GetAllPlanten()
        {
            return _dataImportService.GetAllImportData().Planten;
        }

        public List<PlantDto> GetAllPlantenUitDB()
        {
            List<PlantDto> plantDtos = new List<PlantDto>();
            plantDtos = _plantReadRepository.GetAllPlanten();
            return plantDtos;
        }
    }
}
