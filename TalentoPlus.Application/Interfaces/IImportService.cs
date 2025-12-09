using System.IO;
using System.Threading.Tasks;

namespace TalentoPlus.Application.Interfaces
{
    public interface IImportService
    {
        Task ImportEmpleadosAsync(Stream fileStream, string fileName);
    }
}
