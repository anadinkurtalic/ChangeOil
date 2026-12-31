using ChangeOil.Model.Responses;

namespace ChangeOil.Services
{
    public interface IReportService
    {
        /// <summary>The report of the signed-in employee's workshop for the period (both days included).</summary>
        Task<ReportResponse> GetAsync(DateOnly dateFrom, DateOnly dateTo);

        /// <summary>The same report as a PDF document, in the language of the request.</summary>
        Task<byte[]> GeneratePdfAsync(DateOnly dateFrom, DateOnly dateTo);
    }
}
