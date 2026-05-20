using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class ReservaConfiguration : IEntityTypeConfiguration<ReservaEntity>
    {
        public void Configure(EntityTypeBuilder<ReservaEntity> builder)
        {
            builder.ToTable("Reserva");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.CodigoReserva)
                .HasColumnName("codigo_reserva")
                .HasMaxLength(8)
                .IsRequired();

            builder.HasIndex(e => e.CodigoReserva).IsUnique();

            builder.Property(e => e.UsuarioId)
                .HasColumnName("usuario_id")
                .IsRequired();

            builder.Property(e => e.FechaReserva)
                .HasColumnName("fecha_reserva")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(e => e.Estado)
                .HasColumnName("estado")
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("pendiente");

            builder.Property(e => e.TotalPrecio)
                .HasColumnName("total_precio")
                .HasPrecision(10, 2)
                .IsRequired();

            // Relaciones
            builder.HasOne(e => e.Usuario)
                .WithMany(u => u.Reservas)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints & Triggers (Fallback para EF Core 7+ OUTPUT clause)
            builder.ToTable(t => {
                t.HasCheckConstraint("CK_TotalPrecio", "total_precio >= 0");
                t.HasTrigger("TR_Reserva_AnyTrigger"); 
            });
        }
    }
}