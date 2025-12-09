using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmpleadosController : ControllerBase
    {
        private readonly IPdfService _pdfService;

        public EmpleadosController(IPdfService pdfService)
        {
            _pdfService = pdfService;
        }

        [HttpGet("{documento}/pdf")]
        public async Task<IActionResult> GetEmpleadoPdf(string documento)
        {
            try
            {
                var pdfBytes = await _pdfService.GenerateEmpleadoCvAsync(documento);
                return File(pdfBytes, "application/pdf", $"CV_{documento}.pdf");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al generar PDF", Details = ex.Message });
            }
        }

        [HttpGet("me/cv")]
        public async Task<IActionResult> GetMyCV()
        {
            try
            {
                // Get documento from JWT claims
                var documento = User.FindFirst("Documento")?.Value;
                
                if (string.IsNullOrEmpty(documento))
                {
                    return Unauthorized(new { Error = "Token inválido o falta el claim de Documento" });
                }

                var pdfBytes = await _pdfService.GenerateEmpleadoCvAsync(documento);
                return File(pdfBytes, "application/pdf", $"MiCV_{documento}.pdf");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Error al generar PDF", Details = ex.Message });
            }
        }
    }
}
