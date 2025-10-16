using Microsoft.EntityFrameworkCore;

namespace ConsoleApp6.Application;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(params object[] keyValues);
    Task<T> CreateAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(params object[] keyValues);
}
