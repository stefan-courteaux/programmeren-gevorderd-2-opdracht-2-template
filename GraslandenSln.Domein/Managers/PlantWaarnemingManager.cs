using GraslandenSln.Domein.Dtos;
using GraslandenSln.Domein.Dtos.Waarnemingen;
using GraslandenSln.Domein.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Managers
{
    public class PlantWaarnemingManager
    {
        private readonly IPlantWaarnemingReadRepository _plantWaarnemingReadRepository;
        private readonly IPlantWaarnemingCUDRepository _plantWaarnemingCUDRepository;
        private readonly IDataImportService _dataImportService;

        public PlantWaarnemingManager(IPlantWaarnemingReadRepository plantWaarnemingReadRepository, IPlantWaarnemingCUDRepository plantWaarnemingCUDRepository, IDataImportService dataImportService)
        {
            _plantWaarnemingReadRepository = plantWaarnemingReadRepository;
            _plantWaarnemingCUDRepository = plantWaarnemingCUDRepository;
            _dataImportService = dataImportService;
        }

        public PlantWaarnemingManager(IDataImportService dataImportService)
        {
            _dataImportService = dataImportService;
        }
    }
}
