using AspTaskGeneric_DAL.Repository.Abstracts;
using AspTaskGeneric_Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;

namespace AspTaskGeneric_DAL.Repository.Concretes;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{


    public CategoryRepository(StoreAppDbContext context) : base(context)
    {
    }
    public async Task<Category?> GetCategoryByNameAsync(string name)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
    }
}
