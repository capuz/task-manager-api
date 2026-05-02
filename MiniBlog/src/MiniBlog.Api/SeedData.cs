using Microsoft.AspNetCore.Identity;
using MiniBlog.Core.Entities;
using MiniBlog.Infrastructure.Data;

namespace MiniBlog.Api;

public static class SeedData
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context)
    {
        // Create Admin role
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // Create default admin user
        var adminEmail = "admin@miniblog.local";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin",
                Email = adminEmail,
                DisplayName = "Administrador",
                IsAdmin = true,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "admin123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed sample posts if none exist
        if (!context.BlogPosts.Any())
        {
            context.BlogPosts.AddRange(
                new BlogPost
                {
                    Title = "Bienvenido al MiniBlog",
                    Slug = "bienvenido-al-miniblog",
                    Summary = "Primer post de ejemplo para el miniblog educativo en Azure.",
                    Content = @"<p>Este es el primer post de nuestro miniblog construido con .NET 8 y desplegado en Azure.</p>
<p>El objetivo de este proyecto es aprender el ecosistema Azure de forma pr\u00e1ctica:</p>
<ul>
<li>Azure App Service</li>
<li>Azure SQL Database</li>
<li>Azure Blob Storage</li>
<li>Azure SignalR Service</li>
<li>Azure Key Vault</li>
<li>Azure Application Insights</li>
<li>Azure DevOps CI/CD</li>
</ul>",
                    AuthorId = "admin",
                    AuthorName = "Administrador",
                    IsPublished = true
                },
                new BlogPost
                {
                    Title = "Segundo post: Arquitectura Clean",
                    Slug = "segundo-post-arquitectura-clean",
                    Summary = "Explicaci\u00f3n de la arquitectura en capas usada en este proyecto.",
                    Content = "<p>Este proyecto usa Clean Architecture con separaci\u00f3n en 4 capas: Core, Infrastructure, Api y Web.</p>",
                    AuthorId = "admin",
                    AuthorName = "Administrador",
                    IsPublished = true
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
