using Wiz.Domain.PedidoAggregate.Enums;
using Wiz.Domain.SeedWork;

namespace Wiz.Domain.PedidoAggregate
{
    public interface IPedidoRepository : IBaseRepository<Pedido>
    {
        Task<IEnumerable<Pedido>> GetAllAsync(StatusPedido? status = null);
        Task<Pedido?> GetByIdWithItensAsync(Guid id);
    }
}