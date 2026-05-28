using Microsoft.Extensions.Logging;
using Wiz.Domain.PedidoAggregate;
using Wiz.Domain.PedidoAggregate.Enums;
using Wiz.Domain.SeedWork;
using WizCo.Application.Common;
using WizCo.Application.Pedidos.Models.Request;
using WizCo.Application.Pedidos.Models.Response;
using WizCo.Application.Validators;
using static Wiz.Domain.SeedWork.NotificationModel;


namespace WizCo.Application.Pedidos.Services
{
    public class PedidosService(
        INotification notification,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork,
        ILogger<PedidosService> logger
    ) : BaseService(notification), IPedidosService
    {
        public Task<List<PedidoResponse>> GetAllAsync(StatusPedido? status = null) => ExecuteAsync(async () =>
        {
            logger.LogInformation("Buscando pedidos. Filtro status: {Status}", status?.ToString() ?? "Todos");

            var pedidos = await pedidoRepository.GetAllAsync(status);

            return pedidos.Select(p => (PedidoResponse)p).ToList();
        });

        public Task<PedidoResponse> GetByIdAsync(Guid id) => ExecuteAsync(async () =>
        {
            logger.LogInformation("Buscando pedido {PedidoId}", id);

            var pedido = await pedidoRepository.GetByIdWithItensAsync(id);

            if (pedido is null)
            {
                _notification.AddNotification("GetPedido", "Pedido não encontrado.", ENotificationType.NotFound);
                return new PedidoResponse();
            }

            return (PedidoResponse)pedido;
        });

        public Task<PedidoResponse> CreateAsync(CreatePedidoRequest request) => ExecuteAsync(async () =>
        {
            Validate(request, new CreatePedidoRequestValidator());

            if (_notification.HasNotification)
                return new PedidoResponse();

            var itens = request.Itens.Select(i =>
                new ItemPedido(i.ProdutoNome, i.Quantidade, i.PrecoUnitario));

            var pedido = Pedido.Create(request.ClienteNome, itens);

            await pedidoRepository.InsertOrUpdateAsync(pedido);
            await unitOfWork.SaveChangesAsync();

            logger.LogInformation("Pedido {PedidoId} criado para {ClienteNome}.", pedido.Id, pedido.ClienteNome);

            return (PedidoResponse)pedido;
        });

        public Task<BaseResponse<object>> CancelarAsync(Guid id) => ExecuteAsync<BaseResponse<object>>(async () =>
        {
            var pedido = await pedidoRepository.GetByIdWithItensAsync(id);

            if (pedido is null)
            {
                _notification.AddNotification("CancelarPedido", "Pedido não encontrado.", ENotificationType.NotFound);
                return BaseResponse<object>.Fail(_notification.NotificationModel);
            }

            try
            {
                pedido.Cancelar();
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning("Regra violada ao cancelar pedido {PedidoId}: {Msg}", id, ex.Message);
                _notification.AddNotification("CancelarPedido", ex.Message, ENotificationType.BusinessRules);
                return BaseResponse<object>.Fail(_notification.NotificationModel);
            }

            await pedidoRepository.UpdateAsync(pedido);
            await unitOfWork.SaveChangesAsync();

            logger.LogInformation("Pedido {PedidoId} cancelado.", id);
            return BaseResponse<object>.Ok(null);
        });
    }
}