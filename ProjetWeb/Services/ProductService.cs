namespace ProjetWeb.Services;

using ProjetWeb.Data;
using ProjetWeb.Models;
using Microsoft.EntityFrameworkCore;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Product>> GetAllAsync() =>
        await _context.Products.AsNoTracking().ToListAsync();

    public async Task<Product?> GetByIdAsync(int id) =>
        await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Product>> GetMoreExpensiveThanAsync(decimal minPrice) =>
        await _context.Products.AsNoTracking()
            .Where(p => p.Price > minPrice)
            .OrderBy(p => p.Price)
            .ToListAsync();

    public async Task<Product> CreateAsync(string name, decimal price, int? supplierId, int? rawMaterialId)
    {
        var product = new Product
        {
            Name = name,
            Price = price,
            SupplierId = supplierId,
            RawMaterialId = rawMaterialId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> UpdatePriceAsync(int id, decimal newPrice)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.Price = newPrice;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Product>> GetBySupplierIdAsync(int supplierId) =>
        await _context.Products.AsNoTracking()
            .Where(p => p.SupplierId == supplierId)
            .ToListAsync();

    public async Task<IEnumerable<Product>> GetByRawMaterialIdAsync(int rawMaterialId) =>
        await _context.Products.AsNoTracking()
            .Where(p => p.RawMaterialId == rawMaterialId)
            .ToListAsync();
}
