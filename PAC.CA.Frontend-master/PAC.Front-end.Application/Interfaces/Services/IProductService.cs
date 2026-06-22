using PAC.Front_end.Application.DTOs;

namespace PAC.Front_end.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductDTO[]> GetAllProductsAsync();
}
