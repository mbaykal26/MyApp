using Microsoft.EntityFrameworkCore;
using MyApp.DataAccess;
using MyApp.Entities;

public class BrandRepository : IBrandService
{
    private readonly AppDbContext _context;
    public BrandRepository(AppDbContext context) => _context = context;

    public async Task<List<Brand>> GetAllAsync() => await _context.Brands.ToListAsync();
    public async Task<Brand?> GetByIdAsync(int id) => await _context.Brands.FindAsync(id);
    public async Task AddAsync(Brand brand)
    {
        _context.Brands.Add(brand);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Brand brand)
    {
        _context.Brands.Update(brand);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var b = await _context.Brands.FindAsync(id);
        if (b != null) _context.Brands.Remove(b);
        await _context.SaveChangesAsync();
    }
}
