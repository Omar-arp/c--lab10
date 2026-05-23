using TuApp.Infrastructure.Context;
using TuApp.Infrastructure.Models;
using TuApp.Infrastructure.Repositories.Implementations;
using TuApp.Infrastructure.Repositories.Interfaces;
using TuApp.Infrastructure.UnitOfWork.Interfaces;

namespace TuApp.Infrastructure.UnitOfWork.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IGenericRepository<User> Users { get; }
    public IGenericRepository<Ticket> Tickets { get; }
    public IGenericRepository<Role> Roles { get; }
    public IGenericRepository<Response> Responses { get; }
    public IGenericRepository<UserRole> UserRoles { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;

        Users = new GenericRepository<User>(_context);
        Tickets = new GenericRepository<Ticket>(_context);
        Roles = new GenericRepository<Role>(_context);
        Responses = new GenericRepository<Response>(_context);
        UserRoles = new GenericRepository<UserRole>(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}