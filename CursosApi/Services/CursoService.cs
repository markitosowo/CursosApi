using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;

namespace CursosApi.Services;

public class CursoService : ICommonService<CursoDto, CursoInsertDto, CursoUpdateDto>
{
    private readonly IRepository<Curso> _cursoRepository;
    private readonly IRepository<Inscripcion> _inscripcionRepository;

    public List<string> Errors { get; } = new();

    public CursoService(IRepository<Curso> cursoRepository, IRepository<Inscripcion> inscripcionRepository)
    {
        _cursoRepository = cursoRepository;
        _inscripcionRepository = inscripcionRepository;
    }

    public async Task<IEnumerable<CursoDto>> Get() =>
        (await _cursoRepository.Get()).Select(ToDto);

    public async Task<CursoDto?> GetById(int id)
    {
        var curso = await _cursoRepository.GetById(id);
        return curso == null ? null : ToDto(curso);
    }

    public async Task<CursoDto> Add(CursoInsertDto insertDto)
    {
        var curso = new Curso
        {
            Titulo = insertDto.Titulo,
            Descripcion = insertDto.Descripcion,
            Precio = insertDto.Precio,
            DuracionHoras = insertDto.DuracionHoras,
            CategoriaId = insertDto.CategoriaId,
            InstructorId = insertDto.InstructorId
        };

        await _cursoRepository.Add(curso);
        await _cursoRepository.Save();

        return ToDto(curso);
    }

    public async Task<CursoDto?> Update(int id, CursoUpdateDto updateDto)
    {
        var curso = await _cursoRepository.GetById(id);
        if (curso == null) return null;

        curso.Titulo = updateDto.Titulo;
        curso.Descripcion = updateDto.Descripcion;
        curso.Precio = updateDto.Precio;
        curso.DuracionHoras = updateDto.DuracionHoras;
        curso.CategoriaId = updateDto.CategoriaId;
        curso.InstructorId = updateDto.InstructorId;

        _cursoRepository.Update(curso);
        await _cursoRepository.Save();

        return ToDto(curso);
    }

    public async Task<CursoDto?> Delete(int id)
    {
        var curso = await _cursoRepository.GetById(id);
        if (curso == null) return null;

        _cursoRepository.Delete(curso);
        await _cursoRepository.Save();

        return ToDto(curso);
    }

    public async Task<bool> Validate(CursoInsertDto insertDto)
    {
        if (await _cursoRepository.Exists(c => c.Titulo == insertDto.Titulo && c.InstructorId == insertDto.InstructorId))
        {
            Errors.Add("El instructor ya tiene un curso con ese título");
            return false;
        }
        return true;
    }

    public async Task<bool> Validate(int id, CursoUpdateDto updateDto)
    {
        if (await _cursoRepository.Exists(c => c.Titulo == updateDto.Titulo && c.InstructorId == updateDto.InstructorId && c.CursoId != id))
        {
            Errors.Add("El instructor ya tiene otro curso con ese título");
            return false;
        }
        return true;
    }

    public async Task<bool> ValidateDelete(int id)
    {
        if (await _inscripcionRepository.Exists(i => i.CursoId == id))
        {
            Errors.Add("No se puede eliminar el curso porque tiene alumnos inscritos");
            return false;
        }
        return true;
    }

    private static CursoDto ToDto(Curso curso) => new()
    {
        CursoId = curso.CursoId,
        Titulo = curso.Titulo,
        Descripcion = curso.Descripcion,
        Precio = curso.Precio,
        DuracionHoras = curso.DuracionHoras,
        CategoriaId = curso.CategoriaId,
        InstructorId = curso.InstructorId
    };
}
