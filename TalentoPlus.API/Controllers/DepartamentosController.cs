using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentosController : ControllerBase
    {
        private readonly IDepartamentoRepository _departamentoRepository;

        public DepartamentosController(IDepartamentoRepository departamentoRepository)
        {
            _departamentoRepository = departamentoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departamentos = await _departamentoRepository.GetAllAsync();
            return Ok(departamentos);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartamentoDto departamentoDto)
        {
            if (string.IsNullOrWhiteSpace(departamentoDto.Nombre))
            {
                return BadRequest("El nombre es requerido");
            }

            var departamento = new Departamento
            {
                Nombre = departamentoDto.Nombre
            };

            await _departamentoRepository.AddAsync(departamento);
            await _departamentoRepository.SaveChangesAsync();

            return Ok(departamento);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var departamento = await _departamentoRepository.GetByIdAsync(id);
            if (departamento == null)
            {
                return NotFound();
            }
            return Ok(departamento);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartamentoDto departamentoDto)
        {
            var departamento = await _departamentoRepository.GetByIdAsync(id);
            if (departamento == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(departamentoDto.Nombre))
            {
                return BadRequest("El nombre es requerido");
            }

            departamento.Nombre = departamentoDto.Nombre;
            _departamentoRepository.Update(departamento);
            await _departamentoRepository.SaveChangesAsync();

            return Ok(departamento);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var departamento = await _departamentoRepository.GetByIdAsync(id);
            if (departamento == null)
            {
                return NotFound();
            }

            _departamentoRepository.Delete(departamento);
            await _departamentoRepository.SaveChangesAsync();

            return NoContent();
        }
    }

    public class DepartamentoDto
    {
        public string Nombre { get; set; } = string.Empty;
    }
}
