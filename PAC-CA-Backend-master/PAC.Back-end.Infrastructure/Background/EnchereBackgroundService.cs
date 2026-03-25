//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using PAC.Back_end.Application.Interfaces.Services;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace PAC.Back_end.Infrastructure.Background;

//public class EnchereBackgroundService : BackgroundService
//{
//    private readonly IServiceScopeFactory _scopeFactory;

//    public EnchereBackgroundService(IServiceScopeFactory scopeFactory)
//    {
//        _scopeFactory = scopeFactory;
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        while (!stoppingToken.IsCancellationRequested)
//        {
//            using var scope = _scopeFactory.CreateScope();

//            var service = scope.ServiceProvider.GetRequiredService<IEnchereService>();

//            await service.CheckAndCloseEncheresAsync();

//            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
//        }
//    }
//}

