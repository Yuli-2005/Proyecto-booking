using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IReservaDataMapper
    {   
        ReservaModel ToModel(ReservaEntity entity);
        ReservaEntity ToEntity(ReservaModel model);
    }
}