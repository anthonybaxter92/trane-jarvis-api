using FluentValidation;
using System.Text;

namespace JARVIS.Infrastructure.ApiService.Middlewares
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (ValidationException ex)
            {
                // Crear un objeto de respuesta con el formato deseado
                var response = new
                {
                    code = 409, // Código de conflicto, como mencionaste
                    message = "Validation failed: " + string.Join(", ", ex.Errors.Select(e => e.ErrorMessage)),
                    data = (object)null
                };

                // Configurar el código de estado de la respuesta
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

                // Escribir la respuesta personalizada en JSON
                await httpContext.Response.WriteAsJsonAsync(response);
            }
        }
    }


}
