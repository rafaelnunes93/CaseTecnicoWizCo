using WizCo.Application.Common;
using WizCo.Application.Pedidos.Models.Request;
using WizCo.Application.Pedidos.Models.Response;
using Wiz.Domain.PedidoAggregate.Enums;

namespace WizCo.Application.Pedidos.Services
{
    public interface IPedidosService
    {
        Task<List<PedidoResponse>> GetAllAsync(StatusPedido? status = null);
        Task<PedidoResponse> GetByIdAsync(Guid id);
        Task<PedidoResponse> CreateAsync(CreatePedidoRequest request);
        Task<BaseResponse<object>> CancelarAsync(Guid id);
    }
}