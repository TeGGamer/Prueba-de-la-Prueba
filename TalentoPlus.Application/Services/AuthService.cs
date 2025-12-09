using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IEmpleadoRepository _empleadoRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public AuthService(
            IEmpleadoRepository empleadoRepository,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _empleadoRepository = empleadoRepository;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<string> RegisterAsync(RegisterDto registerDto)
        {
            // Check if employee already exists by Documento (still unique) or Email
            var existingEmpleado = await _empleadoRepository.GetByDocumentoAsync(registerDto.Documento);
            if (existingEmpleado != null)
            {
                throw new InvalidOperationException("El documento ya está registrado.");
            }
            
            var existingEmail = await _empleadoRepository.GetByEmailAsync(registerDto.Email);
             if (existingEmail != null)
            {
                throw new InvalidOperationException("El email ya está registrado.");
            }

            // Create new employee
            var empleado = new Empleado
            {
                Documento = registerDto.Documento,
                Nombres = registerDto.Nombres,
                Apellidos = registerDto.Apellidos,
                FechaNacimiento = registerDto.FechaNacimiento,
                Direccion = registerDto.Direccion,
                Telefono = registerDto.Telefono,
                Email = registerDto.Email,
                Password = registerDto.Password, // Store plain text as requested/implied
                Cargo = registerDto.Cargo,
                Salario = registerDto.Salario,
                FechaIngreso = registerDto.FechaIngreso,
                Estado = registerDto.Estado,
                NivelEducativo = registerDto.NivelEducativo,
                PerfilProfesional = registerDto.PerfilProfesional,
                DepartamentoId = registerDto.DepartamentoId
            };

            await _empleadoRepository.AddAsync(empleado);
            await _empleadoRepository.SaveChangesAsync();

            // Send welcome email
            await _emailService.SendWelcomeEmailAsync(
                empleado.Email,
                $"{empleado.Nombres} {empleado.Apellidos}"
            );

            return "Registro exitoso. Se ha enviado un correo de bienvenida.";
        }

        public async Task<string?> LoginAsync(LoginDto loginDto)
        {
            // Validate credentials (Email and Password)
            var empleado = await _empleadoRepository.GetByEmailAsync(loginDto.Email);
            
            if (empleado == null || empleado.Password != loginDto.Password)
            {
                return null; // Invalid credentials
            }

            // Generate JWT token
            var token = GenerateJwtToken(empleado);
            return token;
        }

        private string GenerateJwtToken(Empleado empleado)
        {
            var secretKey = _configuration["JwtSettings:SecretKey"];
            var issuer = _configuration["JwtSettings:Issuer"];
            var audience = _configuration["JwtSettings:Audience"];
            var expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationMinutes"] ?? "60");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey ?? ""));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, empleado.Documento),
                new Claim("Documento", empleado.Documento),
                new Claim("Nombres", empleado.Nombres),
                new Claim("Email", empleado.Email),
                new Claim("Rol", empleado.Estado == "Activo" ? "User" : "Inactive"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
