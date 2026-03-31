using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TrafficViolationTicketSystem.Application.Interfaces;
using TrafficViolationTicketSystem.Application.Services;
using TrafficViolationTicketSystem.Infrastructure.Data;

namespace TrafficViolationTicketSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DriverService>();
        services.AddScoped<VehicleService>();
        services.AddScoped<TicketService>();
        services.AddScoped<ViolationTypeService>();
        services.AddScoped<OfficerService>();

        return services;
    }
}
