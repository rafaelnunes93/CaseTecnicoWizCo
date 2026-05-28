using Wiz.Domain.PedidoAggregate.Enums;
using Wiz.Domain.SeedWork;

namespace Wiz.Domain.PedidoAggregate
{
    public class Pedido : IAggregateRoot
    {
        public Guid Id { get; private set; }
        public string ClienteNome { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public StatusPedido Status { get; private set; }
        public decimal ValorTotal { get; private set; }

        private readonly List<ItemPedido> _itens = new();
        public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

        protected Pedido() { }

        private Pedido(string clienteNome)
        {
            Id = Guid.NewGuid();
            ClienteNome = clienteNome;
            DataCriacao = DateTime.UtcNow;
            Status = StatusPedido.Novo;
            ValorTotal = 0;
        }

        public static Pedido Create(string clienteNome, IEnumerable<ItemPedido> itens)
        {
            var pedido = new Pedido(clienteNome);
            foreach (var item in itens)
                pedido.AdicionarItem(item);
            return pedido;
        }

        public void AdicionarItem(ItemPedido item)
        {
            _itens.Add(item);
            RecalcularValorTotal();
        }

        public void Cancelar()
        {
            if (Status == StatusPedido.Pago)
                throw new InvalidOperationException("Pedido pago não pode ser cancelado.");
            Status = StatusPedido.Cancelado;
        }

        public void Pagar()
        {
            if (Status == StatusPedido.Cancelado)
                throw new InvalidOperationException("Pedido cancelado não pode ser pago.");
            Status = StatusPedido.Pago;
        }

        private void RecalcularValorTotal()
        {
            ValorTotal = _itens.Sum(i => i.PrecoUnitario * i.Quantidade);
        }
    }
}