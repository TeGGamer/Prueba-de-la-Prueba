using System.Threading.Tasks;

namespace TalentoPlus.Application.Interfaces
{
    public interface IPdfService
    {
        Task<byte[]> GenerateEmpleadoCvAsync(string documento);
    }
}
