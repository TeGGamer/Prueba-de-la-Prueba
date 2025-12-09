using CsvHelper;
using CsvHelper.Configuration;
using ExcelDataReader;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Services
{
    public class ImportService : IImportService
    {
        private readonly IDepartamentoRepository _departamentoRepository;
        private readonly IEmpleadoRepository _empleadoRepository;

        public ImportService(IDepartamentoRepository departamentoRepository, IEmpleadoRepository empleadoRepository)
        {
            _departamentoRepository = departamentoRepository;
            _empleadoRepository = empleadoRepository;
        }

        public async Task ImportEmpleadosAsync(Stream fileStream, string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (extension == ".csv")
            {
                await ImportFromCsvAsync(fileStream);
            }
            else if (extension == ".xlsx" || extension == ".xls")
            {
                await ImportFromExcelAsync(fileStream);
            }
            else
            {
                throw new NotSupportedException($"File format '{extension}' is not supported. Only .csv, .xlsx, and .xls files are allowed.");
            }
        }

        private async Task ImportFromCsvAsync(Stream fileStream)
        {
            using var reader = new StreamReader(fileStream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            });

            var records = csv.GetRecords<EmpleadoCsvDto>();

            foreach (var record in records)
            {
                await ProcessEmpleadoAsync(
                    record.Departamento,
                    record.Documento,
                    record.Nombres,
                    record.Apellidos,
                    record.FechaNacimiento,
                    record.Direccion,
                    record.Telefono,
                    record.Email,
                    record.Cargo,
                    record.Salario,
                    record.FechaIngreso,
                    record.Estado,
                    record.NivelEducativo,
                    record.PerfilProfesional
                );
            }
            await _empleadoRepository.SaveChangesAsync();
        }

        private async Task ImportFromExcelAsync(Stream fileStream)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using var reader = ExcelReaderFactory.CreateReader(fileStream);
            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true
                }
            });

            var dataTable = result.Tables[0];

            foreach (DataRow row in dataTable.Rows)
            {
                string departamento = row["Departamento"]?.ToString() ?? "Sin Departamento";
                string documento = row["Documento"]?.ToString() ?? string.Empty;

                if (string.IsNullOrEmpty(documento)) continue;

                string nombres = row["Nombres"]?.ToString() ?? string.Empty;
                string apellidos = row["Apellidos"]?.ToString() ?? string.Empty;
                DateTime.TryParse(row["FechaNacimiento"]?.ToString(), out DateTime fechaNacimiento);
                string direccion = row["Direccion"]?.ToString() ?? string.Empty;
                string telefono = row["Telefono"]?.ToString() ?? string.Empty;
                string email = row["Email"]?.ToString() ?? string.Empty;
                string cargo = row["Cargo"]?.ToString() ?? string.Empty;
                decimal.TryParse(row["Salario"]?.ToString(), out decimal salario);
                DateTime.TryParse(row["FechaIngreso"]?.ToString(), out DateTime fechaIngreso);
                string estado = row["Estado"]?.ToString() ?? string.Empty;
                string nivelEducativo = row["NivelEducativo"]?.ToString() ?? string.Empty;
                string perfilProfesional = row["PerfilProfesional"]?.ToString() ?? string.Empty;

                await ProcessEmpleadoAsync(
                    departamento,
                    documento,
                    nombres,
                    apellidos,
                    fechaNacimiento,
                    direccion,
                    telefono,
                    email,
                    cargo,
                    salario,
                    fechaIngreso,
                    estado,
                    nivelEducativo,
                    perfilProfesional
                );
            }

            await _empleadoRepository.SaveChangesAsync();
        }

        private async Task ProcessEmpleadoAsync(
            string departamentoNombre,
            string documento,
            string nombres,
            string apellidos,
            DateTime fechaNacimiento,
            string direccion,
            string telefono,
            string email,
            string cargo,
            decimal salario,
            DateTime fechaIngreso,
            string estado,
            string nivelEducativo,
            string perfilProfesional)
        {
            // 1. Handle Departamento
            var departamento = await _departamentoRepository.GetByNombreAsync(departamentoNombre);
            if (departamento == null)
            {
                departamento = new Departamento { Nombre = departamentoNombre };
                await _departamentoRepository.AddAsync(departamento);
                await _departamentoRepository.SaveChangesAsync(); // Save to get ID
            }

            // 2. Handle Empleado
            var empleado = await _empleadoRepository.GetByDocumentoAsync(documento);
            if (empleado == null)
            {
                empleado = new Empleado
                {
                    Documento = documento,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    FechaNacimiento = fechaNacimiento,
                    Direccion = direccion,
                    Telefono = telefono,
                    Email = email,
                    Cargo = cargo,
                    Salario = salario,
                    FechaIngreso = fechaIngreso,
                    Estado = estado,
                    NivelEducativo = nivelEducativo,
                    PerfilProfesional = perfilProfesional,
                    DepartamentoId = departamento.Id
                };
                await _empleadoRepository.AddAsync(empleado);
            }
            else
            {
                // Update existing employee
                empleado.Nombres = nombres;
                empleado.Apellidos = apellidos;
                empleado.FechaNacimiento = fechaNacimiento;
                empleado.Direccion = direccion;
                empleado.Telefono = telefono;
                empleado.Email = email;
                empleado.Cargo = cargo;
                empleado.Salario = salario;
                empleado.FechaIngreso = fechaIngreso;
                empleado.Estado = estado;
                empleado.NivelEducativo = nivelEducativo;
                empleado.PerfilProfesional = perfilProfesional;
                empleado.DepartamentoId = departamento.Id;

                await _empleadoRepository.UpdateAsync(empleado);
            }
        }

        private class EmpleadoCsvDto
        {
            public string Departamento { get; set; } = string.Empty;
            public string Documento { get; set; } = string.Empty;
            public string Nombres { get; set; } = string.Empty;
            public string Apellidos { get; set; } = string.Empty;
            public DateTime FechaNacimiento { get; set; }
            public string Direccion { get; set; } = string.Empty;
            public string Telefono { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Cargo { get; set; } = string.Empty;
            public decimal Salario { get; set; }
            public DateTime FechaIngreso { get; set; }
            public string Estado { get; set; } = string.Empty;
            public string NivelEducativo { get; set; } = string.Empty;
            public string PerfilProfesional { get; set; } = string.Empty;
        }
    }
}
