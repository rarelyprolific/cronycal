using Cronycal.Data;
using Microsoft.EntityFrameworkCore;

namespace Cronycal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // **** Add services ****
            var connectionString = builder.Configuration.GetConnectionString("CronycalDatabase")
                ?? throw new InvalidOperationException(
                    "Connection string 'CronycalDatabase' not found."
                );
            builder.Services.AddDbContext<CronycalContext>(options =>
                options.UseSqlite(connectionString)
            );

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            // **** Build application ****
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
                app.MapOpenApi();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllers();

            // **** Run application ****
            app.Run();
        }
    }
}
