namespace DemoPPLT.Services
{
    public class ProductService : IProductService
    {
        public void DeleteProduct(int id)
        {
            // Business logic giả lập
            Console.WriteLine($"Product {id} đã bị xóa!");
        }
    }
}
