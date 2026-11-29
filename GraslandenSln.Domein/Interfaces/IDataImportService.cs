using GraslandenSln.Domein.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraslandenSln.Domein.Interfaces
{
    public interface IDataImportService
    {
        InventarisatieImportResultDto GetAllImportData();
    }
}
