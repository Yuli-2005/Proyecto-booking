using System;
using System.ComponentModel.DataAnnotations;

namespace Microservicio.Booking.Business.DTOs.Vuelo
{
    public class CrearVueloRequest
    {
        [Required(ErrorMessage = "El número de vuelo es obligatorio")]
        [RegularExpression(@"^[A-Z]{2,3}-\d{3,4}$", ErrorMessage = "El formato del número de vuelo debe ser como SKW-100")]
        public string NumeroVuelo { get; set; }

        [Required(ErrorMessage = "La aerolínea es obligatoria")]
        public int AerolineaId { get; set; }

        [Required(ErrorMessage = "El origen es obligatorio")]
        public int OrigenId { get; set; }

        [Required(ErrorMessage = "El destino es obligatorio")]
        public int DestinoId { get; set; }

        [Required(ErrorMessage = "La fecha de salida es obligatoria")]
        public DateTime FechaSalida { get; set; }

        [Required(ErrorMessage = "La fecha de llegada es obligatoria")]
        public DateTime FechaLlegada { get; set; }

        [Required(ErrorMessage = "La duración es obligatoria")]
        public TimeSpan Duracion { get; set; }

        [Required(ErrorMessage = "El avión es obligatorio")]
        public int AvionId { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public string Estado { get; set; } = "Programado";
    }
}
