using Moq;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Application.Services;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;
using Xunit;

namespace TalentoPlus.Tests.UnitTests
{
    public class AuthServiceTests
    {
        private readonly Mock<IEmpleadoRepository> _mockEmpleadoRepo;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _mockEmpleadoRepo = new Mock<IEmpleadoRepository>();
            _mockEmailService = new Mock<IEmailService>();
            _mockConfiguration = new Mock<IConfiguration>();

            // Setup JWT configuration
            _mockConfiguration.Setup(c => c["JwtSettings:SecretKey"]).Returns("TalentoPlus-Super-Secret-Key-For-JWT-Testing");
            _mockConfiguration.Setup(c => c["JwtSettings:Issuer"]).Returns("TestIssuer");
            _mockConfiguration.Setup(c => c["JwtSettings:Audience"]).Returns("TestAudience");
            _mockConfiguration.Setup(c => c["JwtSettings:ExpirationMinutes"]).Returns("60");

            _authService = new AuthService(
                _mockEmpleadoRepo.Object,
                _mockEmailService.Object,
                _mockConfiguration.Object);
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsJwtToken()
        {
            // Arrange
            var empleado = new Empleado
            {
                Documento = "12345678",
                Nombres = "Test",
                Apellidos = "User",
                Email = "test@example.com",
                Estado = "Activo"
            };

            _mockEmpleadoRepo.Setup(r => r.GetByDocumentoAsync("12345678"))
                .ReturnsAsync(empleado);

            var loginDto = new Application.DTOs.LoginDto
            {
                Password = "12345678",
                Email = "test@example.com"
            };

            // Act
            var token = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.NotNull(token);
            Assert.Contains(".", token); // JWT tokens contain dots
        }

        [Fact]
        public async Task LoginAsync_WithInvalidCredentials_ReturnsNull()
        {
            // Arrange
            var empleado = new Empleado
            {
                Documento = "12345678",
                Email = "correct@example.com",
                Estado = "Activo"
            };

            _mockEmpleadoRepo.Setup(r => r.GetByDocumentoAsync("12345678"))
                .ReturnsAsync(empleado);

            var loginDto = new Application.DTOs.LoginDto
            {
                Password = "12345678",
                Email = "wrong@example.com" // Wrong email
            };

            // Act
            var token = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.Null(token);
        }
    }
}
