using GraslandenSln.Domein.Dtos.Locaties;
using GraslandenSln.Domein.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Managers
{
    public class CampusManager
    {
        private readonly ICampusReadRepository _campusReadRepository;
        private readonly ICampusCUDRepository _campusCUDRepository;
        private readonly IDataImportService? _dataImportService;

        public CampusManager(ICampusReadRepository campusReadRepository, ICampusCUDRepository campusCUDRepository, IDataImportService dataImportService)
        {
            _campusReadRepository = campusReadRepository;
            _campusCUDRepository = campusCUDRepository;
            _dataImportService = dataImportService;
        }

        public CampusManager(ICampusReadRepository campusReadRepository, ICampusCUDRepository campusCUDRepository)
        {
            _campusReadRepository = campusReadRepository;
            _campusCUDRepository = campusCUDRepository;
        }

        public List<CampusDto> GetAllCampussenUitDB()
        {
            return _campusReadRepository.GetAllCampussenUitDB();
        }

        public void InsertCampus(CampusImportDto campusDto)
        {
            _campusCUDRepository.InsertCampus(campusDto);
        }
    }
}
