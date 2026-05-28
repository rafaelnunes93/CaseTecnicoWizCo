using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wiz.Domain.PedidoAggregate;
using Wiz.Infra.Data.MapEntities.Seeds;

namespace Wiz.Infra.Data.MapEntities
{
    public class PedidoMap : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.ToTable("Pedidos");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.ClienteNome)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.DataCriacao)
                .IsRequired();

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(p => p.ValorTotal)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.HasMany(p => p.Itens)
                .WithOne()
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(PedidoSeed.Pedidos());
        }
    }
}