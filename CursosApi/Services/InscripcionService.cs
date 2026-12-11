using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;

namespace CursosApi.Services;

public class InscripcionService : ICommonService<InscripcionDto, InscripcionInsertDto, InscripcionUpdateDto>
{
    private readonly IRepository<Inscripcion> _inscripcionRepository;

    public List<string> Errors { get; } = new();

    public InscripcionService(IRepository<Inscripcion> inscripcionRepository)
    {
        _inscripcionRepository = inscripcionRepository;
    }

    public async Task<IEnumerable<InscripcionDto>> Get() =>
        (await _inscripcionRepository.Get()).Select(ToDto);

    public async Task<InscripcionDto?> GetById(int id)
    {
        var inscripcion = await _inscripcionRepository.GetById(id);
        return inscripcion == null ? null : ToDto(inscripcion);
    }

    public async Task<InscripcionDto> Add(InscripcionInsertDto insertDto)
    {
        var inscripcion = new Inscripcion
        {
            AlumnoId = insertDto.AlumnoId,
            CursoId = insertDto.CursoId,
            Calificacion = insertDto.Calificacion,
            FechaInscripcion = DateTime.UtcNow
        };

        await _inscripcionRepository.Add(inscripcion);
        await _inscripcionRepository.Save();

        return ToDto(inscripcion);
    }

    public async Task<InscripcionDto?> Update(int id, InscripcionUpdateDto updateDto)
    {
        var inscripcion = await _inscripcionRepository.GetById(id);
        if (inscripcion == null) return null;

        inscripcion.AlumnoId = updateDto.AlumnoId;
        inscripcion.CursoId = updateDto.CursoId;
        inscripcion.Calificacion = updateDto.Calificacion;

        _inscripcionRepository.Update(inscripcion);
        await _inscripcionRepository.Save();

        return ToDto(inscripcion);
    }

    public async Task<InscripcionDto?> Delete(int id)
    {
        var inscripcion = await _inscripcionRepository.GetById(id);
        if (inscripcion == null) return null;

        _inscripcionRepository.Delete(inscripcion);
        await _inscripcionRepository.Save();

        return ToDto(inscripcion);
    }

    public async Task<bool> Validate(InscripcionInsertDto insertDto)
    {
        if (await _inscripcionRepository.Exists(i => i.AlumnoId == insertDto.AlumnoId && i.CursoId == insertDto.CursoId))
        {
            Errors.Add("El alumno ya está inscrito en ese curso");
            return false;
        }
        return true;
    }

    public async Task<bool> Validate(int id, InscripcionUpdateDto updateDto)
    {
        if (await _inscripcionRepository.Exists(i => i.AlumnoId == updateDto.AlumnoId && i.CursoId == updateDto.CursoId && i.InscripcionId != id))
        {
            Errors.Add("El alumno ya tiene otra inscripción en ese curso");
            return false;
        }
        return true;
    }

    public Task<bool> ValidateDelete(int id) => Task.FromResult(true);

    private static InscripcionDto ToDto(Inscripcion inscripcion) => new()
    {
        InscripcionId = inscripcion.InscripcionId,
        AlumnoId = inscripcion.AlumnoId,
        CursoId = inscripcion.CursoId,
        FechaInscripcion = inscripcion.FechaInscripcion,
        Calificacion = inscripcion.Calificacion
    };
}
