using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ticketing.Infrastructure.Persistence;
using Ticketing.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Ticketing.Application.Auth;


namespace Ticketing.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(
      this IServiceCollection services, IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

    services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    services.AddIdentityCore<ApplicationUser>(options =>
        {
          options.User.RequireUniqueEmail = true;
          options.Password.RequiredLength = 8;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<AppDbContext>();

    services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
    services.AddScoped<JwtTokenService>();

    services.AddScoped<IAuthService, AuthService>();

    return services;
  }
}
