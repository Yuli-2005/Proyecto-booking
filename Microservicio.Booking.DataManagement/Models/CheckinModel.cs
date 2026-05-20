using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class CheckinModel
    {
        public int Id { get; set; }
        public int ReservaDetalleId { get; set; }
        public int PasajeroId { get; set; }
        public string PasajeroNombre { get; set; }
        public string PasajeroApellido { get; set; }
        public DateTime HoraCheckin { get; set; }
        public string Metodo { get; set; }
        public string Estado { get; set; }
    }
}
