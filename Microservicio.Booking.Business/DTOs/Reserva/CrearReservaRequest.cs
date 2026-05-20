using System;
using System.ComponentModel.DataAnnotations;

namespace Microservicio.Booking.Business.DTOs.Reserva
{
    public class CrearReservaRequest
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "El código de reserva no puede estar en blanco.")]
        public string CodigoReserva { get; set; }
        
        [Required]
        public int UsuarioId { get; set; }
        
        public DateTime FechaReserva { get; set; }
        
        [Required(AllowEmptyStrings = false, ErrorMessage = "El estado no puede estar en blanco.")]
        public string Estado { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "El precio total no puede ser negativo.")]
        public decimal TotalPrecio { get; set; }
    }
}
