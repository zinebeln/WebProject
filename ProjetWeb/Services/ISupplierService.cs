
using ProjetWeb.Models;

namespace ProjetWeb.Services;

public interface ISupplierService
{
    Task<IEnumerable<Supplier>> GetAllAsync();
    Task<Supplier?> GetByIdAsync(int id);
    Task<Supplier> CreateAsync(string name);
    Task<bool> UpdateAsync(int id, string name);
}
