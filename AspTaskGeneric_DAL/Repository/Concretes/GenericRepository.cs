using AspTaskGeneric_DAL.Repository.Abstracts;
using AspTaskGeneric_Domain.Entities.Abstarcts;
using Microsoft.EntityFrameworkCore;

namespace AspTaskGeneric_DAL.Repository.Concretes;

public class GenericRepository<T> : IGenericRepository<T> where T : Entity, new()
{
    protected readonly StoreAppDbContext _context;

    public GenericRepository(StoreAppDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task UpdateAsync(T entity)
    {
        var existingEntity = await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == entity.Id);
        if (existingEntity != null)
        {
            _context.Update(existingEntity);
            existingEntity.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }
}
