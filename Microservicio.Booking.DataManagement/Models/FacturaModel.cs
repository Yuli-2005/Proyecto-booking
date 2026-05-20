using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class FacturaModel
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public string NumeroFactura { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaEmision { get; set; }
        public string PdfUrl { get; set; }
    }
}