using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class TarifaModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool PermiteCambio { get; set; }
        public decimal PorcentajeReembolso { get; set; }
        public bool EquipajeMano { get; set; }
        public int EquipajeBodegaKgs { get; set; }
    }
}
