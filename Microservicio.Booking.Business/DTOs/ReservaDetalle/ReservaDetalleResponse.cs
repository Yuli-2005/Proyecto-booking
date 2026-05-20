namespace Microservicio.Booking.Business.DTOs.ReservaDetalle
{
    public class ReservaDetalleResponse
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public int VueloId { get; set; }
        public int ClaseId { get; set; }
        public int TarifaId { get; set; }
        public decimal PrecioPagado { get; set; }
    }
}
