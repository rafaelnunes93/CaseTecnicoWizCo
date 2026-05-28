using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wiz.Domain.PedidoAggregate;
using Wiz.Domain.PedidoAggregate.Enums;
using WizCo.Application.ItensPedidos.Models.Response;

namespace WizCo.Application.Pedidos.Models.Response
{
    public class PedidoResponse
    {
        public Guid Id { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public StatusPedido Status { get; set; }
        public decimal ValorTotal { get; set; }
        public List<ItemPedidoResponse> Itens { get; set; } = new();

        public static explicit operator PedidoResponse(Pedido pedido)
        {
            if (pedido is null) return new PedidoResponse();
            return new PedidoResponse
            {
                Id = pedido.Id,
                ClienteNome = pedido.ClienteNome,
                DataCriacao = pedido.DataCriacao,
                Status = pedido.Status,
                ValorTotal = pedido.ValorTotal,
                Itens = pedido.Itens.Select(i => (ItemPedidoResponse)i).ToList()
            };
        }
    }
}
