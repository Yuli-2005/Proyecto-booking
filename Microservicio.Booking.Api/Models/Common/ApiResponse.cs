namespace Microservicio.Booking.Api.Models.Common
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; }

        public ApiResponse(T data, string message = null)
        {
            Data = data;
            Message = message ?? "Operación exitosa";
        }
    }
}
