using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class TarifaFiltroModel
    {
        public string Nombre { get; set; }
        public bool? PermiteCambio { get; set; }
    }
}