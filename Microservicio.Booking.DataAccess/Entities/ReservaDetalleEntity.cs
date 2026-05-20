namespace Microservicio.Booking.DataAccess.Entities
{
    public class ReservaDetalleEntity
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public int VueloId { get; set; }
        public int ClaseId { get; set; }
        public int TarifaId { get; set; }
        public decimal PrecioPagado { get; set; }

        public virtual ReservaEntity Reserva { get; set; }
        public virtual VueloEntity Vuelo { get; set; }
        public virtual ClaseEntity Clase { get; set; }
        public virtual TarifaEntity Tarifa { get; set; }
        public virtual ICollection<CheckinEntity> Checkins { get; set; }
    }
}