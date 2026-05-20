using System;
using System.Collections.Generic;

namespace Microservicio.Booking.DataAccess.Entities
{
    public class VueloEntity
    {
        public int Id { get; set; }
        public string NumeroVuelo { get; set; }
        public int AerolineaId { get; set; }
        public int OrigenId { get; set; }
        public int DestinoId { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaLlegada { get; set; }
        public TimeSpan Duracion { get; set; }
        public int AvionId { get; set; }
        public string Estado { get; set; }

        public virtual AerolineaEntity Aerolinea { get; set; }
        public virtual AeropuertoEntity Origen { get; set; }
        public virtual AeropuertoEntity Destino { get; set; }
        public virtual AvionEntity Avion { get; set; }
        public virtual ICollection<ReservaDetalleEntity> ReservaDetalles { get; set; }
    }
}