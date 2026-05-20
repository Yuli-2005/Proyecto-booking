using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class FacturaFiltroModel
    {
        public int? ReservaId { get; set; }
        public string NumeroFactura { get; set; }
    }
}
