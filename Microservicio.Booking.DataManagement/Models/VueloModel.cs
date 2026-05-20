using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class VueloModel
    {
        public int Id { get; set; }
        public string NumeroVuelo { get; set; }
        public int AerolineaId { get; set; }
        public string AerolineaNombre { get; set; }
        public int OrigenId { get; set; }
        public string OrigenCodigo { get; set; }
        public string OrigenCiudad { get; set; }
        public int DestinoId { get; set; }
        public string DestinoCodigo { get; set; }
        public string DestinoCiudad { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaLlegada { get; set; }
        public TimeSpan Duracion { get; set; }
        public int AvionId { get; set; }
        public string AvionMatricula { get; set; }
        public string Estado { get; set; }
    }
}

