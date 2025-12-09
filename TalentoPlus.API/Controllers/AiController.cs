using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiController : ControllerBase
    {
        private readonly IAiService _aiService;

        public AiController(IAiService aiService)
        {
            _aiService = aiService;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] AiQuestionDto request)
        {
            if (string.IsNullOrWhiteSpace(request?.Question))
            {
                return BadRequest(new { Error = "La pregunta es requerida" });
            }

            var response = await _aiService.AskAsync(request.Question);
            return Ok(new { Answer = response });
        }
    }

    public class AiQuestionDto
    {
        public string Question { get; set; } = string.Empty;
    }
}
