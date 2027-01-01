using ChangeOil.Model.Messages;
using ChangeOil.Model.Requests;
using ChangeOil.Model.Responses;

namespace ChangeOil.Services
{
    public interface IReportService
    {
        /// <summary>The report of the signed-in employee's workshop for the period (both days included).</summary>
        Task<ReportResponse> GetAsync(DateOnly dateFrom, DateOnly dateTo);

        /// <summary>The same report as a PDF document, in the language of the request.</summary>
        Task<byte[]> GeneratePdfAsync(DateOnly dateFrom, DateOnly dateTo);

        /// <summary>
        /// The email with the PDF report for the accountant; the address is remembered for the workshop.
        /// Sending it is left to the caller (RabbitMQ and the Worker).
        /// </summary>
        Task<EmailMessage> PrepareEmailAsync(ReportSendRequest request);
    }
}
