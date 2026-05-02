using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniBlog.Core.Entities;
using MiniBlog.Core.Interfaces;
using MiniBlog.Infrastructure.Data;
using MiniBlog.Infrastructure.Repositories;
using MiniBlog.Infrastructure.Services;

namespace MiniBlog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Identity
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Repositories
        services.AddScoped<IBlogRepository, BlogRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();

        // Blob Storage (conditional)
        var blobConnection = configuration.GetConnectionString("BlobStorage");
        if (!string.IsNullOrEmpty(blobConnection))
        {
            services.AddSingleton<IBlobStorageService>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<BlobStorageService>>();
                return new BlobStorageService(blobConnection, "blog-images", logger);
            });
        }
        else
        {
            services.AddSingleton<IBlobStorageService, NoOpBlobStorageService>();
        }

        return services;
    }
}
