using System;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class AuditoriaEntity
    {
        public int Id { get; set; }
        public int? UsuarioId { get; set; }
        public string Accion { get; set; }
        public string TablaAfectada { get; set; }
        public int? RegistroId { get; set; }
        public string DatosAnteriores { get; set; }
        public string DatosNuevos { get; set; }
        public string IpAddress { get; set; }
        public DateTime FechaHora { get; set; }

        public virtual UsuarioEntity Usuario { get; set; }
    }
}