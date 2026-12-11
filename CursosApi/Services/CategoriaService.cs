using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;

namespace CursosApi.Services;

public class CategoriaService : ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto>
{
    private readonly IRepository<Categoria> _categoriaRepository;
    private readonly IRepository<Curso> _cursoRepository;

    public List<string> Errors { get; } = new();

    public CategoriaService(IRepository<Categoria> categoriaRepository, IRepository<Curso> cursoRepository)
    {
        _categoriaRepository = categoriaRepository;
        _cursoRepository = cursoRepository;
    }

    public async Task<IEnumerable<CategoriaDto>> Get() =>
        (await _categoriaRepository.Get()).Select(ToDto);

    public async Task<CategoriaDto?> GetById(int id)
    {
        var categoria = await _categoriaRepository.GetById(id);
        return categoria == null ? null : ToDto(categoria);
    }

    public async Task<CategoriaDto> Add(CategoriaInsertDto insertDto)
    {
        var categoria = new Categoria
        {
            Nombre = insertDto.Nombre,
            Descripcion = insertDto.Descripcion
        };

        await _categoriaRepository.Add(categoria);
        await _categoriaRepository.Save();

        return ToDto(categoria);
    }

    public async Task<CategoriaDto?> Update(int id, CategoriaUpdateDto updateDto)
    {
        var categoria = await _categoriaRepository.GetById(id);
        if (categoria == null) return null;

        categoria.Nombre = updateDto.Nombre;
        categoria.Descripcion = updateDto.Descripcion;

        _categoriaRepository.Update(categoria);
        await _categoriaRepository.Save();

        return ToDto(categoria);
    }

    public async Task<CategoriaDto?> Delete(int id)
    {
        var categoria = await _categoriaRepository.GetById(id);
        if (categoria == null) return null;

        _categoriaRepository.Delete(categoria);
        await _categoriaRepository.Save();

        return ToDto(categoria);
    }

    public async Task<bool> Validate(CategoriaInsertDto insertDto)
    {
        if (await _categoriaRepository.Exists(c => c.Nombre == insertDto.Nombre))
        {
            Errors.Add("Ya existe una categoría con ese nombre");
            return false;
        }
        return true;
    }

    public async Task<bool> Validate(int id, CategoriaUpdateDto updateDto)
    {
        if (await _categoriaRepository.Exists(c => c.Nombre == updateDto.Nombre && c.CategoriaId != id))
        {
            Errors.Add("Ya existe otra categoría con ese nombre");
            return false;
        }
        return true;
    }

    public async Task<bool> ValidateDelete(int id)
    {
        if (await _cursoRepository.Exists(c => c.CategoriaId == id))
        {
            Errors.Add("No se puede eliminar la categoría porque tiene cursos asociados");
            return false;
        }
        return true;
    }

    private static CategoriaDto ToDto(Categoria categoria) => new()
    {
        CategoriaId = categoria.CategoriaId,
        Nombre = categoria.Nombre,
        Descripcion = categoria.Descripcion
    };
}
