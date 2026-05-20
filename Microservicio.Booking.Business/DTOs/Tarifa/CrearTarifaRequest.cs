using System.ComponentModel.DataAnnotations;

namespace Microservicio.Booking.Business.DTOs.Tarifa
{
    public class CrearTarifaRequest
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "El nombre de la tarifa no puede estar en blanco.")]
        public string Nombre { get; set; }
        
        public bool PermiteCambio { get; set; }
        
        [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
        public decimal PorcentajeReembolso { get; set; }
        
        public bool EquipajeMano { get; set; }
        
        [Range(0, 100, ErrorMessage = "El equipaje en bodega no puede ser negativo.")]
        public int EquipajeBodegaKgs { get; set; }
    }
}
