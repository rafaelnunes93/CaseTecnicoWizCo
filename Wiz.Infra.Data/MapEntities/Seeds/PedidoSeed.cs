using Wiz.Domain.PedidoAggregate.Enums;

namespace Wiz.Infra.Data.MapEntities.Seeds
{
    public static class PedidoSeed
    {
        public static readonly Guid PedidoId1 = new("11111111-1111-1111-1111-111111111111");
        public static readonly Guid PedidoId2 = new("22222222-2222-2222-2222-222222222222");

        public static object[] Pedidos()
        {
            return
            [
                new
                {
                    Id = PedidoId1,
                    ClienteNome = "João Silva",
                    DataCriacao = DateTime.SpecifyKind(new DateTime(2026, 1, 1, 10, 0, 0), DateTimeKind.Utc),
                    Status = StatusPedido.Novo,
                    ValorTotal = 150.00m
                },
                new
                {
                    Id = PedidoId2,
                    ClienteNome = "Maria Souza",
                    DataCriacao = DateTime.SpecifyKind(new DateTime(2026, 1, 2, 14, 0, 0), DateTimeKind.Utc),
                    Status = StatusPedido.Pago,
                    ValorTotal = 300.00m
                }
            ];
        }
    }
}