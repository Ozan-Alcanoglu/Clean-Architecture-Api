using BackendServiceHub.Models;
using BackendServiceHub.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BackendServiceHub.Data;
using BackendServiceHub.DTOs.Product.Requests;
using BackendServiceHub.DTOs.Product.Responses;
using BackendServiceHub.Data.Repositories.Interfaces;
using BackendServiceHub.Data.Repositories.Dao;


namespace BackendServiceHub.Services.Implementations
{
    public class ProductService : BaseService<Product>, IProductService
    {
        private readonly IProductRepository _productRepository;
            
        public ProductService(IProductRepository productRepository, IBaseRepository<Product> baseRepository) 
            : base(baseRepository)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        public async Task<Product> GetProductDetailsAsync(int productId)
        {
            return await GetByIdAsync(productId);
        }

        public async Task<ProductResponse> AddProductAsync(ProductCreateRequest newProduct)
        {
            var product = new Product
            {
                Name = newProduct.Name,
                Description = newProduct.Description,
                Price = newProduct.Price
            };


            return new ProductResponse
            {
                ProductId = product.Id,
                Name = newProduct.Name,
                Description = newProduct.Description,
                Price = newProduct.Price,
 
            };
        }

        public async Task<ProductResponse> UpdateProductAsync(int productId, ProductUpdateRequest updatedProduct)
        {
            var existingProduct = await GetByIdAsync(productId);
            if (existingProduct == null)
            {
                throw new Exception("Product not found");
            }

            existingProduct.Name = updatedProduct.Name;
            existingProduct.Description = updatedProduct.Description;
            existingProduct.Price = updatedProduct.Price;
            

            return new ProductResponse
            {
                ProductId = existingProduct.Id,
                Name = updatedProduct.Name,
                Description = updatedProduct.Description,
                Price = updatedProduct.Price
            };
        }
    }
}