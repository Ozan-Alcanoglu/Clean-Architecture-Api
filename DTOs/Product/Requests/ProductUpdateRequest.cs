
namespace BackendServiceHub.DTOs.Product.Requests
{
    public class ProductUpdateRequest
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}