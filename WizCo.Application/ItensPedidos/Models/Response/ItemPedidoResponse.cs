using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wiz.Domain.PedidoAggregate;

namespace WizCo.Application.ItensPedidos.Models.Response
{
    public class ItemPedidoResponse
    {
        public int Id { get; set; }
        public Guid PedidoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal SubTotal => PrecoUnitario * Quantidade;

        public static explicit operator ItemPedidoResponse(ItemPedido item)
        {
            return new ItemPedidoResponse
            {
                Id = item.Id,
                PedidoId = item.PedidoId,
                ProdutoNome = item.ProdutoNome,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario
            };
        }
    }
}
