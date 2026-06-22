using PAC.Front_end.Application.DTOs;
using PAC.Front_end.Application.Interfaces.HttpClients;
using PAC.Front_end.Application.Interfaces.Services;

namespace PAC.Front_end.Application.Services;

public class ProductService(IProductClient productClient) : IProductService
{
    public async Task<ProductDTO[]> GetAllProductsAsync() =>
        await productClient.GetProductsAsync();
}
