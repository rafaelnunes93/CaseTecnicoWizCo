using Wiz.Domain.PedidoAggregate;
using Wiz.Domain.PedidoAggregate.Enums;
using Xunit;

namespace WizCo.Tests.Pedidos
{
    public class PedidoTests
    {
        private static List<ItemPedido> ItensValidos() =>
        [
            new ItemPedido("Produto A", 2, 50.00m),
            new ItemPedido("Produto B", 1, 100.00m)
        ];

        [Fact]
        public void Create_DeveInstanciarComStatusNovo()
        {
            var pedido = Pedido.Create("João", ItensValidos());
            Assert.Equal(StatusPedido.Novo, pedido.Status);
        }

        [Fact]
        public void Create_DeveCalcularValorTotalAutomaticamente()
        {
            var pedido = Pedido.Create("João", ItensValidos());
            Assert.Equal(200.00m, pedido.ValorTotal);
        }

        [Fact]
        public void Cancelar_PedidoNovo_DeveMudarStatusParaCancelado()
        {
            var pedido = Pedido.Create("João", ItensValidos());
            pedido.Cancelar();
            Assert.Equal(StatusPedido.Cancelado, pedido.Status);
        }

        [Fact]
        public void Cancelar_PedidoPago_DeveLancarExcecao()
        {
            var pedido = Pedido.Create("João", ItensValidos());
            pedido.Pagar();
            var ex = Assert.Throws<InvalidOperationException>(() => pedido.Cancelar());
            Assert.Equal("Pedido pago não pode ser cancelado.", ex.Message);
        }

        [Fact]
        public void Pagar_PedidoCancelado_DeveLancarExcecao()
        {
            var pedido = Pedido.Create("João", ItensValidos());
            pedido.Cancelar();
            var ex = Assert.Throws<InvalidOperationException>(() => pedido.Pagar());
            Assert.Equal("Pedido cancelado não pode ser pago.", ex.Message);
        }
    }
}