namespace WizCo.Application.ItensPedidos.Models.Request
{
    public class CreateOrderItemRequest
    {
        public string ProductName { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}