using GraslandenSln.Domein.Dtos.Export;
using System.Collections.Generic;

namespace GraslandenSln.Domein.Interfaces
{
    public interface IExcelExportBestandIO
    {
        void SchrijfAlleDataNaarExcel(string pad, IEnumerable<ExportRijDto> rijen);
    }
}
