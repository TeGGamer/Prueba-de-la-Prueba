using Moq;
using TalentoPlus.Application.Services;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;
using Xunit;

namespace TalentoPlus.Tests.UnitTests
{
    public class DashboardServiceTests
    {
        [Fact]
        public async Task GetResumenAsync_CalculatesCorrectVacacionesPorcentaje()
        {
            // Arrange
            var mockEmpleadoRepo = new Mock<IEmpleadoRepository>();
            var mockDepartamentoRepo = new Mock<IDepartamentoRepository>();

            var empleados = new List<Empleado>
            {
                new Empleado { Documento = "1", Estado = "Activo", DepartamentoId = 1 },
                new Empleado { Documento = "2", Estado = "Activo", DepartamentoId = 1 },
                new Empleado { Documento = "3", Estado = "Vacaciones", DepartamentoId = 1 },
                new Empleado { Documento = "4", Estado = "Inactivo", DepartamentoId = 1 }
            };

            var departamentos = new List<Departamento>
            {
                new Departamento { Id = 1, Nombre = "IT" }
            };

            mockEmpleadoRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(empleados);
            mockDepartamentoRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(departamentos);

            var service = new DashboardService(mockEmpleadoRepo.Object, mockDepartamentoRepo.Object);

            // Act
            var result = await service.GetResumenAsync();

            // Assert
            Assert.Equal(4, result.TotalEmpleados);
            Assert.Equal(25.00m, result.PorcentajeVacaciones); // 1 of 4 = 25%
            Assert.Equal(2, result.DistribucionEstados.Activos);
            Assert.Equal(1, result.DistribucionEstados.Inactivos);
            Assert.Equal(1, result.DistribucionEstados.Vacaciones);
        }

        [Fact]
        public async Task GetResumenAsync_GroupsEmpleadosByDepartment()
        {
            // Arrange
            var mockEmpleadoRepo = new Mock<IEmpleadoRepository>();
            var mockDepartamentoRepo = new Mock<IDepartamentoRepository>();

            var empleados = new List<Empleado>
            {
                new Empleado { Documento = "1", Estado = "Activo", DepartamentoId = 1 },
                new Empleado { Documento = "2", Estado = "Activo", DepartamentoId = 1 },
                new Empleado { Documento = "3", Estado = "Activo", DepartamentoId = 2 }
            };

            var departamentos = new List<Departamento>
            {
                new Departamento { Id = 1, Nombre = "IT" },
                new Departamento { Id = 2, Nombre = "HR" }
            };

            mockEmpleadoRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(empleados);
            mockDepartamentoRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(departamentos);

            var service = new DashboardService(mockEmpleadoRepo.Object, mockDepartamentoRepo.Object);

            // Act
            var result = await service.GetResumenAsync();

            // Assert
            Assert.Equal(2, result.EmpleadosPorDepartamento.Count);
            Assert.Equal(2, result.EmpleadosPorDepartamento.First(d => d.Departamento == "IT").Cantidad);
            Assert.Equal(1, result.EmpleadosPorDepartamento.First(d => d.Departamento == "HR").Cantidad);
        }
    }
}
