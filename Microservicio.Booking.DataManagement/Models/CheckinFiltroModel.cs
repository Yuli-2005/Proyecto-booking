using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class CheckinFiltroModel
    {
        public int? ReservaDetalleId { get; set; }
        public int? PasajeroId { get; set; }
        public string Metodo { get; set; }
        public string Estado { get; set; }
    }
}
