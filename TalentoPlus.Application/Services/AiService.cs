using Mscc.GenerativeAI;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Services
{
    public class AiService : IAiService
    {
        private readonly IConfiguration _configuration;
        private readonly IEmpleadoRepository _empleadoRepository;
        private readonly IDepartamentoRepository _departamentoRepository;

        public AiService(
            IConfiguration configuration,
            IEmpleadoRepository empleadoRepository,
            IDepartamentoRepository departamentoRepository)
        {
            _configuration = configuration;
            _empleadoRepository = empleadoRepository;
            _departamentoRepository = departamentoRepository;
        }

        public async Task<string> AskAsync(string question)
        {
            var apiKey = _configuration["GeminiSettings:ApiKey"];
            var modelName = _configuration["GeminiSettings:Model"] ?? "gemini-1.5-flash";

            if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_GEMINI_API_KEY_HERE")
            {
                return "Error: La API Key de Gemini no está configurada. Por favor, configure 'GeminiSettings:ApiKey' en appsettings.json";
            }

            // Get employee data for context
            var empleados = await _empleadoRepository.GetAllAsync();
            var departamentos = await _departamentoRepository.GetAllAsync();

            var empleadosList = empleados.Select(e => new
            {
                e.Documento,
                e.Nombres,
                e.Apellidos,
                e.Cargo,
                e.Estado,
                e.Salario,
                Departamento = departamentos.FirstOrDefault(d => d.Id == e.DepartamentoId)?.Nombre ?? "Sin asignar"
            }).ToList();

            // Build system prompt
            var systemPrompt = BuildSystemPrompt(empleadosList);

            try
            {
                var googleAI = new GoogleAI(apiKey: apiKey);
                // Use "models/" prefix for the model name
                var model = googleAI.GenerativeModel(model: $"models/{modelName}");

                var prompt = $@"{systemPrompt}

Pregunta del usuario: {question}

Por favor, responde en español de manera clara y concisa.";

                var response = await model.GenerateContent(prompt);
                return response.Text ?? "No se pudo generar una respuesta.";
            }
            catch (Exception ex)
            {
                return $"Error al comunicarse con Gemini: {ex.Message}";
            }
        }

        private string BuildSystemPrompt(object empleadosData)
        {
            var employeeJson = JsonSerializer.Serialize(empleadosData, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            return $@"Eres un Analista de Datos SQL experto en Recursos Humanos. Tu rol es responder preguntas sobre los empleados de la empresa TalentoPlus.

ESQUEMA DE LA TABLA EMPLEADOS:
- Documento (string, clave primaria): Número de identificación del empleado
- Nombres (string): Nombres del empleado
- Apellidos (string): Apellidos del empleado
- Cargo (string): Puesto de trabajo
- Estado (string): VALORES ESTRICTOS: 'Activo', 'Inactivo', 'Vacaciones'
- Salario (decimal): Salario mensual en pesos
- Departamento (string): Nombre del departamento

DATOS ACTUALES DE EMPLEADOS (en formato JSON):
{employeeJson}

INSTRUCCIONES:
1. Responde la pregunta del usuario basándote ÚNICAMENTE en los datos proporcionados arriba.
2. Si la pregunta requiere cálculos (sumas, promedios, conteos), realízalos con precisión.
3. Si la pregunta no puede ser respondida con los datos disponibles, indícalo claramente.
4. Responde siempre en español, de manera clara y profesional.
5. Si es útil, puedes también sugerir una consulta SQL equivalente (solo SELECT, solo lectura).";
        }
    }
}
