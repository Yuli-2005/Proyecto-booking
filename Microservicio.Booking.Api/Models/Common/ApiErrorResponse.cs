using System.Collections.Generic;

namespace Microservicio.Booking.Api.Models.Common
{
    public class ApiErrorResponse
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public ApiErrorResponse(string message)
        {
            Message = message;
        }

        public ApiErrorResponse(string message, List<string> errors)
        {
            Message = message;
            Errors = errors;
        }
    }
}
