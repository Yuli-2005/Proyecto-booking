using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public interface ICheckinDataMapper
    {
        CheckinModel ToModel(CheckinEntity entity);
        CheckinEntity ToEntity(CheckinModel model);
    }
}