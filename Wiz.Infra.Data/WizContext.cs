using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Wiz.Domain.PedidoAggregate;
using Wiz.Domain.UserAggregate;
using Wiz.Infra.Data.MapEntities;

namespace Wiz.Infra.Data.Context
{

    public class WizContext(DbContextOptions<WizContext> options) : DbContext(options)
    {
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PedidoMap());
            modelBuilder.ApplyConfiguration(new ItemPedidoMap());
            base.OnModelCreating(modelBuilder);
        }
    }

}