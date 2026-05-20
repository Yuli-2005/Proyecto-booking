using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IPasajeroDataMapper
    {
        PasajeroModel ToModel(PasajeroEntity entity);
        PasajeroEntity ToEntity(PasajeroModel model);
    }
}