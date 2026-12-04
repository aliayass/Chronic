using Chronic.Application.Interfaces.Account;
using Chronic.Application.Interfaces.Auth;
using Chronic.Application.Interfaces.Dashboard;
using Chronic.Application.Interfaces.Dictionary;
using Chronic.Application.Interfaces.Journals;
using Chronic.Application.Interfaces.Notes;
using Chronic.Application.Interfaces.Projects;
using Chronic.Application.Interfaces.Search;
using Chronic.Persistence.Contexts;
using Chronic.Persistence.Identity;
using Chronic.Persistence.Repositories;
using Chronic.Persistence.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Chronic.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;

                // Brute-force koruması: 5 hatalı denemede 15 dakika kilit
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager<SignInManager<ApplicationUser>>()
            .AddDefaultTokenProviders()
            .AddErrorDescriber<TurkishIdentityErrorDescriber>();

        // Repository & Service kayıtları
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IJournalRepository, JournalRepository>();
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IDictionaryRepository, DictionaryRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();

        return services;
    }
}
