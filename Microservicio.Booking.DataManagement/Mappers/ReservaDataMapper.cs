using System.Linq;
using Microservicio.Booking.DataAccess.Entities;
using Microservicio.Booking.DataManagement.Models;

namespace Microservicio.Booking.DataManagement.Mappers
{
    public class ReservaDataMapper : IReservaDataMapper
    {
        private readonly IPasajeroDataMapper _pasajeroMapper;
        private readonly IReservaDetalleDataMapper _detalleMapper;
        private readonly IFacturaDataMapper _facturaMapper;

        public ReservaDataMapper()
        {
            _pasajeroMapper = new PasajeroDataMapper();
            _detalleMapper = new ReservaDetalleDataMapper();
            _facturaMapper = new FacturaDataMapper();
        }

        public ReservaModel ToModel(ReservaEntity entity)
        {
            if (entity == null) return null;
            return new ReservaModel
            {
                Id = entity.Id,
                CodigoReserva = entity.CodigoReserva,
                UsuarioId = entity.UsuarioId,
                UsuarioNombre = entity.Usuario?.Nombre,
                FechaReserva = entity.FechaReserva,
                Estado = entity.Estado,
                TotalPrecio = entity.TotalPrecio,
                Detalles = entity.ReservaDetalles?.Select(_detalleMapper.ToModel).ToList(),
                Pasajeros = entity.Pasajeros?.Select(_pasajeroMapper.ToModel).ToList(),
                Factura = _facturaMapper.ToModel(entity.Factura)
            };
        }

        public ReservaEntity ToEntity(ReservaModel model)
        {
            if (model == null) return null;
            return new ReservaEntity
            {
                Id = model.Id,
                CodigoReserva = model.CodigoReserva,
                UsuarioId = model.UsuarioId,
                FechaReserva = model.FechaReserva,
                Estado = model.Estado,
                TotalPrecio = model.TotalPrecio
            };
        }
    }
}