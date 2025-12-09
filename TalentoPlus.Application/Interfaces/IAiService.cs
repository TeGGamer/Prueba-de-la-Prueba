using System.Threading.Tasks;

namespace TalentoPlus.Application.Interfaces
{
    public interface IAiService
    {
        Task<string> AskAsync(string question);
    }
}
