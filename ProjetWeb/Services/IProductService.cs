namespace ProjetWeb.Services;
using ProjetWeb.Models;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetMoreExpensiveThanAsync(decimal minPrice);
    Task<Product> CreateAsync(string name, decimal price, int? supplierId, int? rawMaterialId);
    Task<bool> UpdatePriceAsync(int id, decimal newPrice);

    // BONUS
    Task<IEnumerable<Product>> GetBySupplierIdAsync(int supplierId);
    Task<IEnumerable<Product>> GetByRawMaterialIdAsync(int rawMaterialId);
}
