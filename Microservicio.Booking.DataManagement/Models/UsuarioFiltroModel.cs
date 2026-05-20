using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservicio.Booking.DataManagement.Models
{
    public class UsuarioFiltroModel
    {
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public bool? Activo { get; set; }
    }
}
