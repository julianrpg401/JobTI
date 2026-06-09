using Application.Services;
using Application.Abstractions.Auth;
using Application.Abstractions.Persistence;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class ServiceExtensionInfrastructure
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SqlConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = "Server=(localdb)\\mssqllocaldb;Database=JobTIDev;Trusted_Connection=True;TrustServerCertificate=True;";
            }

            // Add DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IJobApplicationWorkflowService, JobApplicationWorkflowService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEmailVerificationService, EmailVerificationService>();
            services.AddHostedService<StaleInProcessDiscardService>();

            return services;
        }
    }
}
