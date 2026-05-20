using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class ReservaModel
    {
        public int Id { get; set; }
        public string CodigoReserva { get; set; }
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; }
        public DateTime FechaReserva { get; set; }
        public string Estado { get; set; }
        public decimal TotalPrecio { get; set; }
        public List<ReservaDetalleModel> Detalles { get; set; }
        public List<PasajeroModel> Pasajeros { get; set; }
        public FacturaModel Factura { get; set; }
    }
}
