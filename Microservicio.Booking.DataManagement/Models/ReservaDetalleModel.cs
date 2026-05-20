using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class ReservaDetalleModel
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public int VueloId { get; set; }
        public string VueloNumero { get; set; }
        public int ClaseId { get; set; }
        public string ClaseNombre { get; set; }
        public int TarifaId { get; set; }
        public string TarifaNombre { get; set; }
        public decimal PrecioPagado { get; set; }
    }
}
