
using Microsoft.EntityFrameworkCore;
using ProjetWeb.Data;
using ProjetWeb.Models;
using ProjetWeb.Services;

namespace ProjetWeb.Services;

public class RawMaterialService : IRawMaterialService
{
    private readonly AppDbContext _context;
    public RawMaterialService(AppDbContext context) => _context = context;

    public async Task<IEnumerable<RawMaterial>> GetAllAsync() =>
        await _context.RawMaterials.AsNoTracking().ToListAsync();

    public async Task<RawMaterial?> GetByIdAsync(int id) =>
        await _context.RawMaterials.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

    public async Task<RawMaterial> CreateAsync(string name)
    {
        var raw = new RawMaterial { Name = name };
        _context.RawMaterials.Add(raw);
        await _context.SaveChangesAsync();
        return raw;
    }

    public async Task<bool> UpdateAsync(int id, string name)
    {
        var raw = await _context.RawMaterials.FindAsync(id);
        if (raw == null) return false;

        raw.Name = name;
        await _context.SaveChangesAsync();
        return true;
    }
}
