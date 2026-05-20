using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface IVueloDataMapper
    {
        VueloModel ToModel(VueloEntity entity);
        VueloEntity ToEntity(VueloModel model);
    }
}