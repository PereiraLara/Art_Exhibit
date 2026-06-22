using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using PAC.Front_end.Application;
using PAC.Front_end.Application.Interfaces.HttpClients;
using PAC.Front_end.Application.Interfaces.Services;
using PAC.Front_end.Application.Services;
using PAC.Front_end.Infrastructure;
using PAC.Front_end.Infrastructure.HttpClients;
using PAC.Front_end.UI;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("https://localhost:7007/") });

builder.Services.AddHttpClient<IUserClient, UserClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7007/");
});
builder.Services.AddFluentUIComponents();


builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddScoped<OeuvreClient>();
builder.Services.AddScoped<VenteClient>();
builder.Services.AddScoped<EnchereClient>();
builder.Services.AddScoped<IUserService, UserService>();





await builder.Build().RunAsync();
