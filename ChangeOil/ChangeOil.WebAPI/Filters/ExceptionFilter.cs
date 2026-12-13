using System.Net;
using ChangeOil.Model.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ChangeOil.WebAPI.Filters
{
    /// <summary>
    /// Turns every error into the same JSON shape: <c>{ "message": "...", "errors": { "field": ["..."] } }</c>
    /// so the client applications can show a specific message under the matching field.
    /// </summary>
    public class ExceptionFilter : ExceptionFilterAttribute
    {
        private readonly ILogger<ExceptionFilter> _logger;

        public ExceptionFilter(ILogger<ExceptionFilter> logger)
        {
            _logger = logger;
        }

        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is ValidationException validationException)
            {
                foreach (var error in validationException.Errors)
                {
                    context.ModelState.AddModelError(error.PropertyName ?? string.Empty, error.ErrorMessage);
                }

                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                _logger.LogWarning(context.Exception, "Validacija zahtjeva nije uspjela.");
            }
            else if (context.Exception is ClientException clientException)
            {
                context.ModelState.AddModelError("clientError", clientException.Message);
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                _logger.LogWarning("Poslovno pravilo: {Message}", clientException.Message);
            }
            else if (context.Exception is KeyNotFoundException notFoundException)
            {
                context.ModelState.AddModelError("clientError", notFoundException.Message);
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
                _logger.LogWarning("Zapis nije pronađen: {Message}", notFoundException.Message);
            }
            else
            {
                context.ModelState.AddModelError("serverError", "Došlo je do greške na serveru. Pokušajte ponovo kasnije.");
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                _logger.LogError(context.Exception, "Neobrađena greška.");
            }

            var errors = context.ModelState
                .Where(c => c.Value is { Errors.Count: > 0 })
                .ToDictionary(
                    c => c.Key,
                    c => c.Value!.Errors.Select(e => e.ErrorMessage).ToList());

            var message = errors.Values
                .SelectMany(v => v)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                ?? "Zahtjev nije moguće obraditi.";

            context.Result = new JsonResult(new { message, errors })
            {
                StatusCode = context.HttpContext.Response.StatusCode
            };
            context.ExceptionHandled = true;
        }
    }
}
