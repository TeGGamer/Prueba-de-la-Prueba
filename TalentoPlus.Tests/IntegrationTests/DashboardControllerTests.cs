using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace TalentoPlus.Tests.IntegrationTests
{
    public class DashboardControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public DashboardControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetResumen_ReturnsOkWithDashboardData()
        {
            // Act
            var response = await _client.GetAsync("/api/dashboard/resumen");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("totalEmpleados", content);
            Assert.Contains("porcentajeVacaciones", content);
            Assert.Contains("empleadosPorDepartamento", content);
            Assert.Contains("distribucionEstados", content);
        }

        [Fact]
        public async Task GetResumen_ReturnsJsonContentType()
        {
            // Act
            var response = await _client.GetAsync("/api/dashboard/resumen");

            // Assert
            Assert.Equal("application/json; charset=utf-8", 
                response.Content.Headers.ContentType?.ToString());
        }
    }
}
