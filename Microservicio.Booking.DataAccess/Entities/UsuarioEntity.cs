using System;
using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class UsuarioEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Password { get; set; }
        public string Documento { get; set; }
        public string Rol { get; set; } // DBA, ADMIN, VENDEDOR, CLIENTE
        public DateTime FechaRegistro { get; set; }
        public DateTime? UltimoAcceso { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<ReservaEntity> Reservas { get; set; }
        public virtual ICollection<AuditoriaEntity> Auditorias { get; set; }
    }
}