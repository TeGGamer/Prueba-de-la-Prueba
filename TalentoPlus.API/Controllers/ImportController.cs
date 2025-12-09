using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImportController : ControllerBase
    {
        private readonly IImportService _importService;

        public ImportController(IImportService importService)
        {
            _importService = importService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                using var stream = file.OpenReadStream();
                await _importService.ImportEmpleadosAsync(stream, file.FileName);
                return Ok(new { Message = "Importación completada exitosamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Error durante la importación", Error = ex.Message });
            }
        }
    }
}
