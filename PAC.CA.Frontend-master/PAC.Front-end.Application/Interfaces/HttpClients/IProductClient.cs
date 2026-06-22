using PAC.Front_end.Application.DTOs;

namespace PAC.Front_end.Application.Interfaces.HttpClients;

public interface IProductClient
{
    Task<ProductDTO[]> GetProductsAsync();
}
