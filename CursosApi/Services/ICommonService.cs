namespace CursosApi.Services;

public interface ICommonService<T, TI, TU>
{
    List<string> Errors { get; }
    Task<IEnumerable<T>> Get();
    Task<T?> GetById(int id);
    Task<T> Add(TI insertDto);
    Task<T?> Update(int id, TU updateDto);
    Task<T?> Delete(int id);
    Task<bool> Validate(TI insertDto);
    Task<bool> Validate(int id, TU updateDto);
    Task<bool> ValidateDelete(int id);
}
