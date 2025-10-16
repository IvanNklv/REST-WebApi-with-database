using Microsoft.EntityFrameworkCore;
using ConsoleApp6.Infrastructure;
using System.Collections.Generic;

namespace ConsoleApp6.Application;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _db;
    private readonly DbSet<T> _set;
    public Repository(AppDbContext db)
    {
        _db = db;
        _set = _db.Set<T>();
    }

    public Task<List<T>> GetAllAsync() => _set.ToListAsync();

    public async Task<T?> GetByIdAsync(params object[] keyValues)
        => await _set.FindAsync(keyValues);

    public async Task<T> CreateAsync(T entity)
    {
        _set.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _db.Entry(entity).State = EntityState.Modified;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(params object[] keyValues)
    {
        var found = await GetByIdAsync(keyValues);
        if (found is null) return;
        _set.Remove(found);
        await _db.SaveChangesAsync();
    }
}
