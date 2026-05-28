    using System;

    namespace Wiz.Domain.PedidoAggregate
{
        public class ItemPedido
        {
            public int Id { get; private set; }
            public Guid PedidoId { get; private set; }
            public string ProdutoNome { get; private set; }
            public int Quantidade { get; private set; }
            public decimal PrecoUnitario { get; private set; }

            protected ItemPedido() { }

            public ItemPedido(string produtoNome, int quantidade, decimal precoUnitario)
            {
                if (string.IsNullOrWhiteSpace(produtoNome))
                    throw new ArgumentException("Product name cannot be empty.");

                if (quantidade <= 0)
                    throw new ArgumentException("Quantity must be greater than zero.");

                if (precoUnitario <= 0)
                    throw new ArgumentException("Unit price must be greater than zero.");

                ProdutoNome = produtoNome;
                Quantidade = quantidade;
                PrecoUnitario = precoUnitario;
            }


            internal void SetPedidoId(Guid pedidoId)
            {
                PedidoId = pedidoId;
            }
        }
    }