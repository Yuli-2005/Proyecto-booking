using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class VueloFiltroModel
    {
        public string NumeroVuelo { get; set; }
        public int? AerolineaId { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string Estado { get; set; }
        public DateTime? FechaSalida { get; set; }
    }
}
