using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using Microservicio.Booking.DataAccess.Context;
using Microservicio.Booking.DataManagement.Interfaces;

namespace Microservicio.Booking.DataManagement.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BookingDbContext _context;
        private IDbContextTransaction _transaction;

        public UnitOfWork(BookingDbContext context)
        {
            _context = context;

            Aerolineas = new AerolineaDataService(_context);
            Aeropuertos = new AeropuertoDataService(_context);
            Aviones = new AvionDataService(_context);
            Clases = new ClaseDataService(_context);
            Tarifas = new TarifaDataService(_context);
            Usuarios = new UsuarioDataService(_context);
            Pasajeros = new PasajeroDataService(_context);
            Vuelos = new VueloDataService(_context);
            Reservas = new ReservaDataService(_context);
            ReservaDetalles = new ReservaDetalleDataService(_context);
            Checkins = new CheckinDataService(_context);
            Facturas = new FacturaDataService(_context);
        }

        public IAerolineaDataService Aerolineas { get; }
        public IAeropuertoDataService Aeropuertos { get; }
        public IAvionDataService Aviones { get; }
        public IClaseDataService Clases { get; }
        public ITarifaDataService Tarifas { get; }
        public IUsuarioDataService Usuarios { get; }
        public IPasajeroDataService Pasajeros { get; }
        public IVueloDataService Vuelos { get; }
        public IReservaDataService Reservas { get; }
        public IReservaDetalleDataService ReservaDetalles { get; }
        public ICheckinDataService Checkins { get; }
        public IFacturaDataService Facturas { get; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}