using System.Linq.Expressions;

namespace CursosApi.Repository;

public interface IRepository<TEntity> where TEntity : class
{
    Task<IEnumerable<TEntity>> Get();
    Task<TEntity?> GetById(int id);
    Task Add(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task Save();
    Task<bool> Exists(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity?> FirstOrDefault(Expression<Func<TEntity, bool>> predicate);
}
