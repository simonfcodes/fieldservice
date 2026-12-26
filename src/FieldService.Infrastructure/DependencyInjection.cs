using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FieldService.Infrastructure.Persistence;
using FieldService.Domain.Jobs;
using FieldService.Domain.Common;
using FieldService.Infrastructure.Persistence.Repositories;

namespace FieldService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString
    )
    {
        services.AddScoped<IJobRepository, JobRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<FieldServiceDbContext>());
        services.AddDbContext<FieldServiceDbContext>(options =>
            options.UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());
        return services;
    }
}
