using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;

namespace CursosApi.Services;

public class AlumnoService : ICommonService<AlumnoDto, AlumnoInsertDto, AlumnoUpdateDto>
{
    private readonly IRepository<Alumno> _alumnoRepository;
    private readonly IRepository<Inscripcion> _inscripcionRepository;

    public List<string> Errors { get; } = new();

    public AlumnoService(IRepository<Alumno> alumnoRepository, IRepository<Inscripcion> inscripcionRepository)
    {
        _alumnoRepository = alumnoRepository;
        _inscripcionRepository = inscripcionRepository;
    }

    public async Task<IEnumerable<AlumnoDto>> Get() =>
        (await _alumnoRepository.Get()).Select(ToDto);

    public async Task<AlumnoDto?> GetById(int id)
    {
        var alumno = await _alumnoRepository.GetById(id);
        return alumno == null ? null : ToDto(alumno);
    }

    public async Task<AlumnoDto> Add(AlumnoInsertDto insertDto)
    {
        var alumno = new Alumno
        {
            Nombre = insertDto.Nombre,
            Email = insertDto.Email,
            Telefono = insertDto.Telefono,
            Edad = insertDto.Edad
        };

        await _alumnoRepository.Add(alumno);
        await _alumnoRepository.Save();

        return ToDto(alumno);
    }

    public async Task<AlumnoDto?> Update(int id, AlumnoUpdateDto updateDto)
    {
        var alumno = await _alumnoRepository.GetById(id);
        if (alumno == null) return null;

        alumno.Nombre = updateDto.Nombre;
        alumno.Email = updateDto.Email;
        alumno.Telefono = updateDto.Telefono;
        alumno.Edad = updateDto.Edad;

        _alumnoRepository.Update(alumno);
        await _alumnoRepository.Save();

        return ToDto(alumno);
    }

    public async Task<AlumnoDto?> Delete(int id)
    {
        var alumno = await _alumnoRepository.GetById(id);
        if (alumno == null) return null;

        _alumnoRepository.Delete(alumno);
        await _alumnoRepository.Save();

        return ToDto(alumno);
    }

    public async Task<bool> Validate(AlumnoInsertDto insertDto)
    {
        if (await _alumnoRepository.Exists(a => a.Email == insertDto.Email))
        {
            Errors.Add("Ya existe un alumno con ese email");
            return false;
        }
        return true;
    }

    public async Task<bool> Validate(int id, AlumnoUpdateDto updateDto)
    {
        if (await _alumnoRepository.Exists(a => a.Email == updateDto.Email && a.AlumnoId != id))
        {
            Errors.Add("Ya existe otro alumno con ese email");
            return false;
        }
        return true;
    }

    public async Task<bool> ValidateDelete(int id)
    {
        if (await _inscripcionRepository.Exists(i => i.AlumnoId == id))
        {
            Errors.Add("No se puede eliminar el alumno porque tiene inscripciones");
            return false;
        }
        return true;
    }

    private static AlumnoDto ToDto(Alumno alumno) => new()
    {
        AlumnoId = alumno.AlumnoId,
        Nombre = alumno.Nombre,
        Email = alumno.Email,
        Telefono = alumno.Telefono,
        Edad = alumno.Edad
    };
}
