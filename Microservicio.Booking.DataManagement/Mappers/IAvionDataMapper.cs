using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IAvionDataMapper
    {
        AvionModel ToModel(AvionEntity entity);
        AvionEntity ToEntity(AvionModel model);
    }
}