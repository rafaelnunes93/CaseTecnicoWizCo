using Wiz.Domain.SeedWork;

namespace Wiz.Domain.UserAggregate
{
    public interface IUserRepository : IBaseRepository<User>, IUnitOfWork
    {

    }
}
