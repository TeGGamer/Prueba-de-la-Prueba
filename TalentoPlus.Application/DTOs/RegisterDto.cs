using System;

namespace TalentoPlus.Application.DTOs
{
    public class RegisterDto
    {
        public string Documento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public decimal Salario { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Estado { get; set; } = "Activo";
        public string NivelEducativo { get; set; } = string.Empty;
        public string PerfilProfesional { get; set; } = string.Empty;
        public int DepartamentoId { get; set; }
    }
}
