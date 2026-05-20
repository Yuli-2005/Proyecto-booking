using System;
namespace Microservicio.Booking.Business.DTOs.Reserva
{
    public class ActualizarReservaRequest
    {
        public int Id { get; set; }
        public string? CodigoReserva { get; set; }
        public int? UsuarioId { get; set; }
        public DateTime? FechaReserva { get; set; }
        public string? Estado { get; set; }
        public decimal? TotalPrecio { get; set; }
    }
}
