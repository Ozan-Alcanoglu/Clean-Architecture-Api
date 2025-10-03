using BackendServiceHub.Controllers.Interfaces;
using BackendServiceHub.Models;
using BackendServiceHub.DTOs.Product.Requests;
using BackendServiceHub.DTOs.Product.Responses;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BackendServiceHub.Services.Interfaces;



namespace BackendServiceHub.Controllers.Implementations
{
    public class ProductController : BaseController<Product>, IProductController
    {

        private readonly IProductService _productService;

        public ProductController(IProductService productService) 
            : base(productService) 
        {
            _productService = productService;
        }

        [HttpGet("product-details")]
        public async Task<IActionResult> GetProductDetailsAsync(int productId)
        {
            throw new NotImplementedException();
        }

        [HttpPost("add-product")]
        public async Task<IActionResult> AddProductAsync(ProductCreateRequest newProduct)
        {
            throw new NotImplementedException();
        }

        [HttpPut("update-product")]
        public async Task<IActionResult> UpdateProductAsync(int productId, ProductUpdateRequest updatedProduct)
        {
            throw new NotImplementedException();
        }
    }
}