using System.Net.Http.Json;
using PAC.Front_end.Application.DTOs;
using PAC.Front_end.Application.Interfaces.HttpClients;

namespace PAC.Front_end.Infrastructure.HttpClients;

public class ProductClient(HttpClient http) : IProductClient
{
    public async Task<ProductDTO[]> GetProductsAsync() =>
        await http.GetFromJsonAsync<ProductDTO[]>("product") ?? [];
}
