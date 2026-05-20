using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IFacturaDataMapper
    {
        FacturaModel ToModel(FacturaEntity entity);
        FacturaEntity ToEntity(FacturaModel model);
    }
}