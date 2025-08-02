using MyApp.Entities;
using MyApp.Business;
using Microsoft.EntityFrameworkCore;



namespace MyApp.DataAccess
{
    public class ProductRepository : IProductService
    {

       private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context = context;

        public async Task<List<Product>> GetAllAsync() => await _context.Products.Include(p => p.Category).ToListAsync();

        public async Task<Product?> GetByIdAsync(int id) => await _context.Products.FindAsync(id);

        public async Task AddAsync(Entities.Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p != null) _context.Products.Remove(p);
            await _context.SaveChangesAsync();
        }
    
    }
}