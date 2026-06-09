using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace WebAppRazor.Pages
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public class ErrorModel : PageModel
    {
        private readonly ILogger<ErrorModel> _logger;

        public ErrorModel(ILogger<ErrorModel> logger)
        {
            _logger = logger;
        }

        public string? RequestId { get; set; }
        public int? HttpStatusCode { get; set; }
        public string StatusMessage { get; set; } = "Ocurrio un error al procesar tu solicitud.";

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public void OnGet(int? code = null)
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            HttpStatusCode = code ?? HttpContext.Response.StatusCode;

            StatusMessage = HttpStatusCode switch
            {
                400 => "La solicitud no es valida.",
                401 => "Debes iniciar sesion para acceder.",
                403 => "No tienes permiso para acceder a este recurso.",
                404 => "La pagina o recurso que buscas no existe.",
                408 => "La solicitud tardo demasiado. Intenta de nuevo.",
                429 => "Demasiadas solicitudes. Espera un momento.",
                500 => "Ocurrio un error interno en el servidor.",
                503 => "El servicio no esta disponible en este momento.",
                _ => "Ocurrio un error al procesar tu solicitud."
            };

            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (exceptionFeature?.Error is { } ex)
            {
                _logger.LogError(ex, "Unhandled exception at {Path}", exceptionFeature.Path);
            }
        }
    }
}
