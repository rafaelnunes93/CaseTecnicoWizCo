using Microsoft.EntityFrameworkCore;
using Wiz.Domain.PedidoAggregate;
using Wiz.Domain.PedidoAggregate.Enums;
using Wiz.Infra.Data.Context;
using Wiz.Infra.Data.Repositories.Base;


namespace WizCo.Infra.Data.Repositories
{
    public class PedidoRepository(WizContext context)
        : BaseRepository<Pedido>(context), IPedidoRepository
    {
        public async Task<IEnumerable<Pedido>> GetAllAsync(StatusPedido? status = null)
        {
            var query = dbSet
                .Include(p => p.Itens)
                .AsNoTracking();

            if (status.HasValue)
                query = query.Where(p => p.Status == status.Value);

            return await query.OrderByDescending(p => p.DataCriacao).ToListAsync();
        }

        public async Task<Pedido?> GetByIdWithItensAsync(Guid id)
        {
            return await dbSet
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}