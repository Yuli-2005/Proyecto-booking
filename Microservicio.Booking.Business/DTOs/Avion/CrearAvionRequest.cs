using System.ComponentModel.DataAnnotations;

namespace Microservicio.Booking.Business.DTOs.Avion
{
    public class CrearAvionRequest
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "La matrícula no puede estar en blanco.")]
        public string Matricula { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "El modelo no puede estar en blanco.")]
        public string Modelo { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "La capacidad (stock) del avión debe ser mayor a 0 y no puede ser negativa.")]
        public int CapacidadTotal { get; set; }

        [Required]
        public int AerolineaId { get; set; }
    }
}
