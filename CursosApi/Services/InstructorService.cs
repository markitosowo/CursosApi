using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;

namespace CursosApi.Services;

public class InstructorService : ICommonService<InstructorDto, InstructorInsertDto, InstructorUpdateDto>
{
    private readonly IRepository<Instructor> _instructorRepository;
    private readonly IRepository<Curso> _cursoRepository;

    public List<string> Errors { get; } = new();

    public InstructorService(IRepository<Instructor> instructorRepository, IRepository<Curso> cursoRepository)
    {
        _instructorRepository = instructorRepository;
        _cursoRepository = cursoRepository;
    }

    public async Task<IEnumerable<InstructorDto>> Get() =>
        (await _instructorRepository.Get()).Select(ToDto);

    public async Task<InstructorDto?> GetById(int id)
    {
        var instructor = await _instructorRepository.GetById(id);
        return instructor == null ? null : ToDto(instructor);
    }

    public async Task<InstructorDto> Add(InstructorInsertDto insertDto)
    {
        var instructor = new Instructor
        {
            Nombre = insertDto.Nombre,
            Email = insertDto.Email,
            Especialidad = insertDto.Especialidad
        };

        await _instructorRepository.Add(instructor);
        await _instructorRepository.Save();

        return ToDto(instructor);
    }

    public async Task<InstructorDto?> Update(int id, InstructorUpdateDto updateDto)
    {
        var instructor = await _instructorRepository.GetById(id);
        if (instructor == null) return null;

        instructor.Nombre = updateDto.Nombre;
        instructor.Email = updateDto.Email;
        instructor.Especialidad = updateDto.Especialidad;

        _instructorRepository.Update(instructor);
        await _instructorRepository.Save();

        return ToDto(instructor);
    }

    public async Task<InstructorDto?> Delete(int id)
    {
        var instructor = await _instructorRepository.GetById(id);
        if (instructor == null) return null;

        _instructorRepository.Delete(instructor);
        await _instructorRepository.Save();

        return ToDto(instructor);
    }

    public async Task<bool> Validate(InstructorInsertDto insertDto)
    {
        if (await _instructorRepository.Exists(i => i.Email == insertDto.Email))
        {
            Errors.Add("Ya existe un instructor con ese email");
            return false;
        }
        return true;
    }

    public async Task<bool> Validate(int id, InstructorUpdateDto updateDto)
    {
        if (await _instructorRepository.Exists(i => i.Email == updateDto.Email && i.InstructorId != id))
        {
            Errors.Add("Ya existe otro instructor con ese email");
            return false;
        }
        return true;
    }

    public async Task<bool> ValidateDelete(int id)
    {
        if (await _cursoRepository.Exists(c => c.InstructorId == id))
        {
            Errors.Add("No se puede eliminar el instructor porque imparte cursos");
            return false;
        }
        return true;
    }

    private static InstructorDto ToDto(Instructor instructor) => new()
    {
        InstructorId = instructor.InstructorId,
        Nombre = instructor.Nombre,
        Email = instructor.Email,
        Especialidad = instructor.Especialidad
    };
}
