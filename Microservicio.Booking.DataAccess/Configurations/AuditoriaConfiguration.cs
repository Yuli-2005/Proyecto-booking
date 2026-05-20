using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microservicio.Booking.DataAccess.Entities;

namespace Microservicio.Booking.DataAccess.Configurations
{
    public class AuditoriaConfiguration : IEntityTypeConfiguration<AuditoriaEntity>
    {
        public void Configure(EntityTypeBuilder<AuditoriaEntity> builder)
        {
            builder.ToTable("Auditoria");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            builder.Property(e => e.UsuarioId)
                .HasColumnName("usuario_id")
                .IsRequired(false);

            builder.Property(e => e.Accion)
                .HasColumnName("accion")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.TablaAfectada)
                .HasColumnName("tabla_afectada")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.RegistroId)
                .HasColumnName("registro_id")
                .IsRequired(false);

            builder.Property(e => e.DatosAnteriores)
                .HasColumnName("datos_anteriores")
                .HasColumnType("TEXT")
                .IsRequired(false);

            builder.Property(e => e.DatosNuevos)
                .HasColumnName("datos_nuevos")
                .HasColumnType("TEXT")
                .IsRequired(false);

            builder.Property(e => e.IpAddress)
                .HasColumnName("ip_address")
                .HasMaxLength(45)
                .IsRequired(false);

            builder.Property(e => e.FechaHora)
                .HasColumnName("fecha_hora")
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // Relaciones
            builder.HasOne(e => e.Usuario)
                .WithMany(u => u.Auditorias)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}