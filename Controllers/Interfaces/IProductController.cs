using BackendServiceHub.Models;
using BackendServiceHub.DTOs.Product.Requests;
using BackendServiceHub.DTOs.Product.Responses;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;


namespace BackendServiceHub.Controllers.Interfaces
{
    public interface IProductController : IBaseController<Product>
    {
        Task<IActionResult> GetProductDetailsAsync(int productId);

        Task<IActionResult> AddProductAsync(ProductCreateRequest newProduct);

        Task<IActionResult> UpdateProductAsync(int productId, ProductUpdateRequest updatedProduct);
    }
}