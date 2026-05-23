using TuApp.Infrastructure.Models;
using TuApp.Infrastructure.Repositories.Interfaces;

namespace TuApp.Infrastructure.UnitOfWork.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<User> Users { get; }
    IGenericRepository<Ticket> Tickets { get; }
    IGenericRepository<Role> Roles { get; }
    IGenericRepository<Response> Responses { get; }
    IGenericRepository<UserRole> UserRoles { get; }

    Task<int> SaveChangesAsync();
}