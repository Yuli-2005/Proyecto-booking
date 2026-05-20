namespace Microservicio.Booking.Business.DTOs.Tarifa
{
    public class ActualizarTarifaRequest
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool PermiteCambio { get; set; }
        public decimal PorcentajeReembolso { get; set; }
        public bool EquipajeMano { get; set; }
        public int EquipajeBodegaKgs { get; set; }
    }
}
