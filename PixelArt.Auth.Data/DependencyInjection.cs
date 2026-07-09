using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PixelArt.Auth.Infra
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAuthInfra(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AuthDbContext>(options =>
                options.UseSqlServer(connectionString));

            return services;
        }
    }
}
