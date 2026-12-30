using Cronycal.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cronycal.Data;

public static class CronycalDataDependencies
{
    public static void AddCronycalDataDependencies(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("CronycalDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'CronycalDatabase' not found."
            );

        services.AddDbContext<CronycalContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IBooksService, BooksService>();
    }
}
