
using Microsoft.EntityFrameworkCore;
using ProjetWeb.Data;
using ProjetWeb.Models;
using ProjetWeb.Services;

namespace ProjetWeb.Services;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _context;
    public SupplierService(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Supplier>> GetAllAsync() =>
        await _context.Suppliers.AsNoTracking().ToListAsync();

    public async Task<Supplier?> GetByIdAsync(int id) =>
        await _context.Suppliers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Supplier> CreateAsync(string name)
    {
        var supplier = new Supplier { Name = name };
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<bool> UpdateAsync(int id, string name)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier == null) return false;

        supplier.Name = name;
        await _context.SaveChangesAsync();
        return true;
    }
}
