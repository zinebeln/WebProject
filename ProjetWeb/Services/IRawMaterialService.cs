namespace ProjetWeb.Services;

using ProjetWeb.Models;

public interface IRawMaterialService
{
    Task<IEnumerable<RawMaterial>> GetAllAsync();
    Task<RawMaterial?> GetByIdAsync(int id);
    Task<RawMaterial> CreateAsync(string name);
    Task<bool> UpdateAsync(int id, string name);
}
