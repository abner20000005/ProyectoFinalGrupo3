using System;
using System.Linq;
using ProyectoFinalGrupo3.DTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProyectoFinalGrupo3.Services
{
    public sealed class PdfAlquilerService : IPdfAlquilerService
    {
        public byte[] GenerarPeriodo(ReportePeriodoDto reporte)
        {
            ArgumentNullException.ThrowIfNull(reporte);

            var items = reporte.Alquileres ?? Array.Empty<AlquilerReporteItemDto>();

            return Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.Letter.Landscape());
                    page.Margin(24);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Background("#0B2545").Padding(12).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("UNICAH - Alquiler de Equipos")
                                    .FontSize(15).Bold().FontColor(Colors.White);
                                c.Item().Text("Reporte Agregado de Alquileres por Período")
                                    .FontSize(10).FontColor(Colors.White);
                            });

                            row.ConstantItem(210).AlignRight().Column(c =>
                            {
                                c.Item().Text($"Desde: {reporte.FechaDesde:dd/MM/yyyy}")
                                    .FontColor(Colors.White);
                                c.Item().Text($"Hasta: {reporte.FechaHasta:dd/MM/yyyy}")
                                    .FontColor(Colors.White);
                            });
                        });

                        col.Item().PaddingTop(8).Text(
                            $"Cantidad de Alquileres: {reporte.CantidadAlquileres}   |   Total Facturado: {reporte.TotalFacturado:C2}")
                            .Bold();
                    });

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(55);
                            columns.RelativeColumn(2.2f);
                            columns.ConstantColumn(75);
                            columns.ConstantColumn(75);
                            columns.ConstantColumn(55);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(85);
                        });

                        table.Header(header =>
                        {
                            static IContainer Cabecera(IContainer c) =>
                                c.Background("#0B2545").Padding(5);

                            header.Cell().Element(Cabecera).Text("Alquiler").FontColor(Colors.White).Bold();
                            header.Cell().Element(Cabecera).Text("Cliente").FontColor(Colors.White).Bold();
                            header.Cell().Element(Cabecera).Text("Entrega").FontColor(Colors.White).Bold();
                            header.Cell().Element(Cabecera).Text("Prevista").FontColor(Colors.White).Bold();
                            header.Cell().Element(Cabecera).AlignRight().Text("Días").FontColor(Colors.White).Bold();
                            header.Cell().Element(Cabecera).Text("Estado").FontColor(Colors.White).Bold();
                            header.Cell().Element(Cabecera).AlignRight().Text("Total").FontColor(Colors.White).Bold();
                        });

                        foreach (var item in items)
                        {
                            static IContainer Celda(IContainer c) =>
                                c.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);

                            table.Cell().Element(Celda).Text($"#{item.AlquilerId}");
                            table.Cell().Element(Celda).Text(item.ClienteNombre);
                            table.Cell().Element(Celda).Text(item.FechaEntrega.ToString("dd/MM/yyyy"));
                            table.Cell().Element(Celda).Text(item.FechaDevolucionPrevista.ToString("dd/MM/yyyy"));
                            table.Cell().Element(Celda).AlignRight().Text(item.DiasFacturables.ToString());
                            table.Cell().Element(Celda).Text(item.Estado);
                            table.Cell().Element(Celda).AlignRight().Text(item.Total.ToString("C2")).Bold();
                        }
                    });

                    page.Footer().AlignRight().Text(text =>
                    {
                        text.Span($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}  |  Página ");
                        text.CurrentPageNumber();
                        text.Span(" de ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        public byte[] GenerarAlquiler(AlquilerReporteItemDto alquiler)
        {
            ArgumentNullException.ThrowIfNull(alquiler);

            var lineas = alquiler.Lineas ?? Array.Empty<LineaAlquilerReporteDto>();

            return Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Background("#0B2545").Padding(12).Text($"ALQUILER #{alquiler.AlquilerId}")
                        .FontSize(18).Bold().FontColor(Colors.White);

                    page.Content().PaddingVertical(12).Column(col =>
                    {
                        col.Item().Text($"Cliente: {alquiler.ClienteNombre}").Bold();
                        col.Item().Text($"Fecha de entrega: {alquiler.FechaEntrega:dd/MM/yyyy}");
                        col.Item().Text($"Fecha devolución prevista: {alquiler.FechaDevolucionPrevista:dd/MM/yyyy}");
                        col.Item().Text($"Días facturables: {alquiler.DiasFacturables}   |   Estado: {alquiler.Estado}");

                        col.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2.4f);
                                columns.ConstantColumn(55);
                                columns.ConstantColumn(75);
                                columns.ConstantColumn(80);
                            });

                            table.Header(header =>
                            {
                                static IContainer Cab(IContainer c) =>
                                    c.Background("#0B2545").Padding(5);

                                header.Cell().Element(Cab).Text("Equipo").FontColor(Colors.White).Bold();
                                header.Cell().Element(Cab).AlignRight().Text("Cant.").FontColor(Colors.White).Bold();
                                header.Cell().Element(Cab).AlignRight().Text("Tarifa").FontColor(Colors.White).Bold();
                                header.Cell().Element(Cab).AlignRight().Text("Subtotal").FontColor(Colors.White).Bold();
                            });

                            foreach (var l in lineas)
                            {
                                static IContainer Cel(IContainer c) =>
                                    c.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);

                                table.Cell().Element(Cel).Text($"{l.EquipoCodigo} - {l.EquipoNombre}");
                                table.Cell().Element(Cel).AlignRight().Text(l.Cantidad.ToString());
                                table.Cell().Element(Cel).AlignRight().Text(l.TarifaDiaria.ToString("C2"));
                                table.Cell().Element(Cel).AlignRight().Text(l.Subtotal.ToString("C2"));
                            }
                        });

                        col.Item().PaddingTop(10).AlignRight()
                            .Text($"TOTAL: {alquiler.Total:C2}")
                            .FontSize(13).Bold();
                    });

                    page.Footer().AlignCenter().Text("UNICAH · Alquiler de Equipos");
                });
            }).GeneratePdf();
        }
    }
}