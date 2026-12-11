using System.Linq.Expressions;
using CursosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CursosApi.Repository;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    private readonly CursosContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public Repository(CursosContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<IEnumerable<TEntity>> Get() =>
        await _dbSet.AsNoTracking().ToListAsync();

    public async Task<TEntity?> GetById(int id) =>
        await _dbSet.FindAsync(id);

    public async Task Add(TEntity entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(TEntity entity) =>
        _dbSet.Update(entity);

    public void Delete(TEntity entity) =>
        _dbSet.Remove(entity);

    public async Task Save() =>
        await _context.SaveChangesAsync();

    public async Task<bool> Exists(Expression<Func<TEntity, bool>> predicate) =>
        await _dbSet.AnyAsync(predicate);

    public async Task<TEntity?> FirstOrDefault(Expression<Func<TEntity, bool>> predicate) =>
        await _dbSet.FirstOrDefaultAsync(predicate);
}
