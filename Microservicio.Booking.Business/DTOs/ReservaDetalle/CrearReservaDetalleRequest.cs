using System.ComponentModel.DataAnnotations;

namespace Microservicio.Booking.Business.DTOs.ReservaDetalle
{
    public class CrearReservaDetalleRequest
    {
        [Required]
        public int ReservaId { get; set; }
        
        [Required]
        public int VueloId { get; set; }
        
        [Required]
        public int ClaseId { get; set; }
        
        [Required]
        public int TarifaId { get; set; }
        
        [Required]
        [Range(0.01, 999999, ErrorMessage = "El precio debe ser un número positivo.")]
        public decimal PrecioPagado { get; set; }
    }
}
