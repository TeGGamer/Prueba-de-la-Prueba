using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Threading.Tasks;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Services
{
    public class PdfService : IPdfService
    {
        private readonly IEmpleadoRepository _empleadoRepository;

        public PdfService(IEmpleadoRepository empleadoRepository)
        {
            _empleadoRepository = empleadoRepository;
            
            // Configure QuestPDF license
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<byte[]> GenerateEmpleadoCvAsync(string documento)
        {
            var empleado = await _empleadoRepository.GetByDocumentoAsync(documento);
            if (empleado == null)
            {
                throw new InvalidOperationException("Empleado no encontrado.");
            }

            // Determine color based on Estado
            var primaryColor = empleado.Estado == "Activo" ? "#16a34a" : "#dc2626"; // Green : Red
            var secondaryColor = empleado.Estado == "Activo" ? "#22c55e" : "#ef4444";

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);

                    // Header
                    page.Header().Height(100).Background(primaryColor).Padding(20).Column(column =>
                    {
                        column.Item().Text($"{empleado.Nombres} {empleado.Apellidos}")
                            .FontSize(28)
                            .Bold()
                            .FontColor(Colors.White);
                        
                        column.Item().Text(empleado.Cargo)
                            .FontSize(16)
                            .FontColor(Colors.White);
                    });

                    // Content
                    page.Content().PaddingVertical(20).Column(column =>
                    {
                        // Personal Information Section
                        column.Item().PaddingBottom(15).Column(col =>
                        {
                            col.Item().Text("Información Personal")
                                .FontSize(18)
                                .Bold()
                                .FontColor(primaryColor);
                            
                            col.Item().PaddingTop(8).LineHorizontal(2).LineColor(secondaryColor);
                        });

                        column.Item().PaddingBottom(20).Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Documento: {empleado.Documento}").FontSize(11);
                                row.RelativeItem().Text($"Email: {empleado.Email}").FontSize(11);
                            });
                            col.Item().PaddingTop(5).Row(row =>
                            {
                                row.RelativeItem().Text($"Teléfono: {empleado.Telefono}").FontSize(11);
                                row.RelativeItem().Text($"Dirección: {empleado.Direccion}").FontSize(11);
                            });
                            col.Item().PaddingTop(5).Text($"Fecha de Nacimiento: {empleado.FechaNacimiento:dd/MM/yyyy}").FontSize(11);
                        });

                        // Professional Profile Section
                        column.Item().PaddingBottom(15).Column(col =>
                        {
                            col.Item().Text("Perfil Profesional")
                                .FontSize(18)
                                .Bold()
                                .FontColor(primaryColor);
                            
                            col.Item().PaddingTop(8).LineHorizontal(2).LineColor(secondaryColor);
                        });

                        column.Item().PaddingBottom(20).Column(col =>
                        {
                            col.Item().Text(empleado.PerfilProfesional)
                                .FontSize(11)
                                .Italic();
                            
                            col.Item().PaddingTop(10).Text($"Nivel Educativo: {empleado.NivelEducativo}")
                                .FontSize(11)
                                .Bold();
                        });

                        // Employment Details Section
                        column.Item().PaddingBottom(15).Column(col =>
                        {
                            col.Item().Text("Detalles de Empleo")
                                .FontSize(18)
                                .Bold()
                                .FontColor(primaryColor);
                            
                            col.Item().PaddingTop(8).LineHorizontal(2).LineColor(secondaryColor);
                        });

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            // Header row
                            table.Cell().Background(primaryColor).Padding(8)
                                .Text("Campo").FontColor(Colors.White).Bold().FontSize(11);
                            table.Cell().Background(primaryColor).Padding(8)
                                .Text("Valor").FontColor(Colors.White).Bold().FontSize(11);

                            // Data rows
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text("Cargo").FontSize(10);
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text(empleado.Cargo).FontSize(10);

                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text("Salario").FontSize(10);
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text($"${empleado.Salario:N2}").FontSize(10);

                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text("Fecha de Ingreso").FontSize(10);
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text(empleado.FechaIngreso.ToString("dd/MM/yyyy")).FontSize(10);

                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text("Departamento").FontSize(10);
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text(empleado.Departamento?.Nombre ?? "Sin asignar").FontSize(10);

                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Text("Estado").FontSize(10);
                            table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                                .Background(empleado.Estado == "Activo" ? Colors.Green.Lighten3 : Colors.Red.Lighten3)
                                .Text(empleado.Estado).FontSize(10).Bold();
                        });
                    });

                    // Footer
                    page.Footer().Height(40).Background(Colors.Grey.Lighten3).Padding(10).AlignCenter().Column(column =>
                    {
                        column.Item().Text($"Hoja de Vida - {empleado.Nombres} {empleado.Apellidos}")
                            .FontSize(10)
                            .FontColor(Colors.Grey.Darken2);
                        
                        column.Item().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(8)
                            .FontColor(Colors.Grey.Darken1);
                    });
                });
            }).GeneratePdf();

            return pdfBytes;
        }
    }
}
