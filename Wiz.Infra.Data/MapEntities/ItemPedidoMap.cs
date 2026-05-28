using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wiz.Domain.PedidoAggregate;
using Wiz.Infra.Data.MapEntities.Seeds;

namespace Wiz.Infra.Data.MapEntities
{
    public class ItemPedidoMap : IEntityTypeConfiguration<ItemPedido>
    {
        public void Configure(EntityTypeBuilder<ItemPedido> builder)
        {
            builder.ToTable("ItensPedidos");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Id)
                .ValueGeneratedOnAdd();

            builder.Property(i => i.PedidoId)
                .IsRequired();

            builder.Property(i => i.ProdutoNome)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(i => i.Quantidade)
                .IsRequired();

            builder.Property(i => i.PrecoUnitario)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.HasData(ItemPedidoSeed.ItemPedidos());
        }
    }
}