using ChangeOil.Model.Responses;
using ChangeOil.Services.Resources;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ChangeOil.Services.Reports
{
    /// <summary>The business report as an A4 PDF document (QuestPDF), with the texts in the language of the request.</summary>
    public static class ReportDocument
    {
        private const string Primary = "#1E4FD8";
        private const string Muted = "#6B7385";
        private const string Border = "#E3E7EF";

        public static byte[] Generate(ReportResponse report)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.DefaultTextStyle(text => text.FontSize(10));

                    page.Header().Column(column =>
                    {
                        column.Item().Text("ChangeOil").FontSize(12).Bold().FontColor(Primary);
                        column.Item().Text(Messages.ReportTitle).FontSize(20).Bold();
                        column.Item().Text(report.WorkshopName).FontSize(13);
                        column.Item().Text(Messages.ReportPeriod(Date(report.DateFrom), Date(report.DateTo))).FontColor(Muted);
                        column.Item().PaddingTop(8).LineHorizontal(1).LineColor(Border);
                    });

                    page.Content().PaddingTop(12).Column(column =>
                    {
                        column.Spacing(14);

                        column.Item().Row(row =>
                        {
                            row.Spacing(10);
                            Card(row.RelativeItem(), Messages.ReportEarnings, Money(report.Earnings),
                                $"{Messages.ReportCash}: {Money(report.EarningsCash)} · {Messages.ReportPayPal}: {Money(report.EarningsPayPal)}");
                            Card(row.RelativeItem(), Messages.ReportFinishedRepairs, report.FinishedRepairs.ToString(CultureInfo.CurrentUICulture),
                                $"{Messages.ReportAverageDuration}: {Messages.ReportDays(report.AverageDurationDays.ToString("0.0", CultureInfo.CurrentUICulture))}");
                        });

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                            });
                            AmountRow(table, Messages.ReportLabour, Money(report.LabourTotal));
                            AmountRow(table, Messages.ReportParts, Money(report.PartsTotal));
                            AmountRow(table, Messages.ReportTotal, Money(report.RepairsTotal), bold: true);
                            AmountRow(table, Messages.ReportAveragePrice, Money(report.AverageRepairPrice));
                            AmountRow(table, Messages.ReportUnpaid, $"{report.UnpaidRepairs} · {Money(report.UnpaidAmount)}");
                        });

                        column.Item().Text(Messages.ReportByService).FontSize(13).Bold();
                        if (report.Services.Count == 0)
                        {
                            column.Item().Text(Messages.ReportNoData).FontColor(Muted);
                        }
                        else
                        {
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(4);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });
                                HeaderRow(table, Messages.ReportService, Messages.ReportCount, Messages.ReportRevenue);
                                foreach (var service in report.Services)
                                {
                                    DataRow(table, service.ServiceName, service.Repairs.ToString(CultureInfo.CurrentUICulture), Money(service.Amount));
                                }
                            });
                        }

                        column.Item().Text(Messages.ReportTopParts).FontSize(13).Bold();
                        if (report.Parts.Count == 0)
                        {
                            column.Item().Text(Messages.ReportNoData).FontColor(Muted);
                        }
                        else
                        {
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(4);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });
                                HeaderRow(table, Messages.ReportPart, Messages.ReportQuantity, Messages.ReportRevenue);
                                foreach (var part in report.Parts)
                                {
                                    DataRow(table, part.PartName, part.Quantity.ToString(CultureInfo.CurrentUICulture), Money(part.Amount));
                                }
                            });
                        }
                    });

                    page.Footer().Row(row =>
                    {
                        row.RelativeItem().Text(Messages.ReportGeneratedAt(DateTime.Now.ToString("dd.MM.yyyy. HH:mm", CultureInfo.InvariantCulture)))
                            .FontSize(8).FontColor(Muted);
                        row.RelativeItem().AlignRight().Text(text =>
                        {
                            text.DefaultTextStyle(style => style.FontSize(8).FontColor(Muted));
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });
                    });
                });
            }).GeneratePdf();
        }

        private static void Card(IContainer container, string title, string value, string details)
        {
            container.Border(1).BorderColor(Border).Padding(10).Column(column =>
            {
                column.Item().Text(title).FontColor(Muted);
                column.Item().Text(value).FontSize(18).Bold();
                column.Item().Text(details).FontSize(9).FontColor(Muted);
            });
        }

        private static void AmountRow(TableDescriptor table, string label, string value, bool bold = false)
        {
            var labelText = table.Cell().BorderBottom(1).BorderColor(Border).PaddingVertical(4).Text(label);
            var valueText = table.Cell().BorderBottom(1).BorderColor(Border).PaddingVertical(4).AlignRight().Text(value);
            if (bold)
            {
                labelText.Bold();
                valueText.Bold();
            }
        }

        private static void HeaderRow(TableDescriptor table, string first, string second, string third)
        {
            table.Header(header =>
            {
                header.Cell().Background("#F8F9FC").Padding(5).Text(first).Bold();
                header.Cell().Background("#F8F9FC").Padding(5).AlignRight().Text(second).Bold();
                header.Cell().Background("#F8F9FC").Padding(5).AlignRight().Text(third).Bold();
            });
        }

        private static void DataRow(TableDescriptor table, string first, string second, string third)
        {
            table.Cell().BorderBottom(1).BorderColor(Border).Padding(5).Text(first);
            table.Cell().BorderBottom(1).BorderColor(Border).Padding(5).AlignRight().Text(second);
            table.Cell().BorderBottom(1).BorderColor(Border).Padding(5).AlignRight().Text(third);
        }

        private static string Money(decimal amount) => $"{amount.ToString("N2", CultureInfo.CurrentUICulture)} KM";

        private static string Date(DateOnly date) => date.ToString("dd.MM.yyyy.", CultureInfo.InvariantCulture);
    }
}
