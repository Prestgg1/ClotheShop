using App.BL.Exceptions;
using System.Net;
using System.Text.Json;

namespace App.API.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context); // Sorğunu növbəti mərhələyə ötürür
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Default olaraq 500
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "Gözlənilməz bir xəta baş verdi.";

            // Xətanın tipinə görə Status Kodu və Mesajı təyin edirik
            if (exception.GetType().IsGenericType &&
                exception.GetType().GetGenericTypeDefinition() == typeof(NotFoundException<>))
            {
                statusCode = (int)HttpStatusCode.NotFound; // 404
                message = exception.Message;
            }
            else if (exception.GetType().IsGenericType &&
                     exception.GetType().GetGenericTypeDefinition() == typeof(ValidationException<>))
            {
                statusCode = (int)HttpStatusCode.UnprocessableEntity; // 422
                message = exception.Message;
            }

            context.Response.StatusCode = statusCode;

            var response = new
            {
                status = statusCode,
                message = message
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}