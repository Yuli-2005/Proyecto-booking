namespace Microservicio.Booking.DataManagement.Models
{
    public class AvionModel
    {
        public int Id { get; set; }
        public string Matricula { get; set; }
        public string Modelo { get; set; }
        public int CapacidadTotal { get; set; }
        public int AerolineaId { get; set; }
        public string AerolineaNombre { get; set; }
    }
}