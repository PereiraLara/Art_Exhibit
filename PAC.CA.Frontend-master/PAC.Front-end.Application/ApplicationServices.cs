using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PAC.Front_end.Application.Interfaces.Services;
using PAC.Front_end.Application.Services;

namespace PAC.Front_end.Application;

public static class ApplicationServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Infrastructure service registrations go here
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOeuvreService, OeuvreService>();
        services.AddScoped<IVenteService, VenteService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEnchereService, EnchereService>();
        return services;
    }
}
