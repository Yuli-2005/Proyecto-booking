using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microservicio.Booking.Api.Models.Common;
using Microservicio.Booking.Business.Exceptions;

namespace Microservicio.Booking.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var response = new ApiErrorResponse("Ocurrió un error interno en el servidor.");

            switch (exception)
            {
                case NotFoundException notFoundEx:
                    statusCode = (int)HttpStatusCode.NotFound;
                    response.Message = notFoundEx.Message;
                    break;
                case ValidationException validationEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    response.Message = validationEx.Message;
                    break;
                case BusinessException businessEx:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    response.Message = businessEx.Message;
                    break;
                default:
                    // Log the actual exception here if a logger is injected
                    response.Message = exception.Message; // Ocultar en prod
                    break;
            }

            context.Response.StatusCode = statusCode;
            
            var result = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            return context.Response.WriteAsync(result);
        }
    }
}
