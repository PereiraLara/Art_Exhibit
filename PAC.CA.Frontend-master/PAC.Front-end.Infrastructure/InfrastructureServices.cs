using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PAC.Front_end.Application.Interfaces.HttpClients;
using PAC.Front_end.Infrastructure.HttpClients;

namespace PAC.Front_end.Infrastructure;

public static class InfrastructureServicesExtension
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Infrastructure service registrations go here
        services.AddHttpClient<IProductClient, ProductClient>(client =>
            client.BaseAddress = new Uri("https://localhost:7007/"));
        services.AddHttpClient<IOeuvreClient, OeuvreClient>(client =>
            client.BaseAddress = new Uri("https://localhost:7007/"));
        services.AddHttpClient<IVenteClient, VenteClient>(client =>
            client.BaseAddress = new Uri("https://localhost:7007/"));
        services.AddHttpClient<IUserClient, UserClient>(client =>
            client.BaseAddress = new Uri("https://localhost:7007/"));
        services.AddHttpClient<IEnchereClient, EnchereClient>(client =>
            client.BaseAddress = new Uri("https://localhost:7007/"));

        // services.AddScoped<IProductClient, ProductClient>();
        return services;
    }
}
