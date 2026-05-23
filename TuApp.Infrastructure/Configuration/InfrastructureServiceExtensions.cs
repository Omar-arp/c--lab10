using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TuApp.Application.Interfaces;
using TuApp.Infrastructure.Context;
using TuApp.Infrastructure.Repositories.Implementations;
using TuApp.Infrastructure.Repositories.Interfaces;
using TuApp.Infrastructure.Services;
using TuApp.Infrastructure.UnitOfWork.Interfaces;
using UnitOfWorkImplementation = TuApp.Infrastructure.UnitOfWork.Implementations.UnitOfWork;

namespace TuApp.Infrastructure.Configuration;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWorkImplementation>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}