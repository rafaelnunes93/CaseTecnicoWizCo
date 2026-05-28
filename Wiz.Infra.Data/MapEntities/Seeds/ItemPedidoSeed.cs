namespace Wiz.Infra.Data.MapEntities.Seeds
{
    public static class ItemPedidoSeed
    {
        public static object[] ItemPedidos()
        {
            return
            [
                new { Id = 1, PedidoId = PedidoSeed.PedidoId1, ProdutoNome = "Notebook Dell",    Quantidade = 1, PrecoUnitario = 100.00m },
                new { Id = 2, PedidoId = PedidoSeed.PedidoId1, ProdutoNome = "Mouse Logitech",   Quantidade = 2, PrecoUnitario = 25.00m  },
                new { Id = 3, PedidoId = PedidoSeed.PedidoId2, ProdutoNome = "Monitor Samsung",  Quantidade = 1, PrecoUnitario = 300.00m }
            ];
        }
    }
}