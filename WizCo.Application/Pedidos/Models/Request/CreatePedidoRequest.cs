namespace WizCo.Application.Pedidos.Models.Request
{
    public class CreatePedidoRequest
    {
        public string ClienteNome { get; set; } = string.Empty;
        public List<CreateItemPedidoRequest> Itens { get; set; } = new();
    }

    public class CreateItemPedidoRequest
    {
        public string ProdutoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}