using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IAeropuertoDataMapper
    {
        AeropuertoModel ToModel(AeropuertoEntity entity);
        AeropuertoEntity ToEntity(AeropuertoModel model);
    }
}