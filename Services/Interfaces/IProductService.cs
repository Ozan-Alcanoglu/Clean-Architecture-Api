using BackendServiceHub.Models;
using BackendServiceHub.DTOs.Product.Requests;
using BackendServiceHub.DTOs.Product.Responses;
using System.Threading.Tasks;
using BackendServiceHub.Services.Interfaces;


namespace BackendServiceHub.Services.Interfaces
{
    public interface IProductService : IBaseService<Product>
    {
        Task<Product> GetProductDetailsAsync(int productId);

        Task<ProductResponse> AddProductAsync(ProductCreateRequest newProduct);

        Task<ProductResponse> UpdateProductAsync(int productId, ProductUpdateRequest updatedProduct);
    }
}