using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Wiz.Domain.PedidoAggregate.Enums;
using Wiz.Domain.SeedWork;
using WizCo.Application.Pedidos.Models.Request;
using WizCo.Application.Pedidos.Services;

namespace WizCo.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/pedidos")]
    public class PedidosController(
        IPedidosService pedidosService,
        INotification notification
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] StatusPedido? status = null)
        {
            var result = await pedidosService.GetAllAsync(status);

            if (notification.HasNotification)
                return StatusCode(notification.GetStatusCode(), notification.NotificationModel);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await pedidosService.GetByIdAsync(id);

            if (notification.HasNotification)
                return StatusCode(notification.GetStatusCode(), notification.NotificationModel);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePedidoRequest request)
        {
            var result = await pedidosService.CreateAsync(request);

            if (notification.HasNotification)
                return StatusCode(notification.GetStatusCode(), notification.NotificationModel);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}/cancelar")]
        public async Task<IActionResult> Cancelar(Guid id)
        {
            var result = await pedidosService.CancelarAsync(id);

            if (notification.HasNotification)
                return StatusCode(notification.GetStatusCode(), notification.NotificationModel);

            return Ok(result);
        }
    }
}
