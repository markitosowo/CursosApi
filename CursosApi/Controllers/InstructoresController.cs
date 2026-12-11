using CursosApi.DTOs;
using CursosApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CursosApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InstructoresController : ControllerBase
{
    private readonly ICommonService<InstructorDto, InstructorInsertDto, InstructorUpdateDto> _instructorService;
    private readonly IValidator<InstructorInsertDto> _insertValidator;
    private readonly IValidator<InstructorUpdateDto> _updateValidator;

    public InstructoresController(
        [FromKeyedServices("instructorService")] ICommonService<InstructorDto, InstructorInsertDto, InstructorUpdateDto> instructorService,
        IValidator<InstructorInsertDto> insertValidator,
        IValidator<InstructorUpdateDto> updateValidator)
    {
        _instructorService = instructorService;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InstructorDto>>> Get() =>
        Ok(await _instructorService.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InstructorDto>> GetById(int id)
    {
        var instructor = await _instructorService.GetById(id);
        if (instructor == null)
            return NotFound(new { mensaje = $"No existe el instructor con id {id}" });

        return Ok(instructor);
    }

    [HttpPost]
    public async Task<ActionResult<InstructorDto>> Add(InstructorInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _instructorService.Validate(insertDto))
            return BadRequest(new { errores = _instructorService.Errors });

        var instructor = await _instructorService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = instructor.InstructorId }, instructor);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<InstructorDto>> Update(int id, InstructorUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _instructorService.Validate(id, updateDto))
            return BadRequest(new { errores = _instructorService.Errors });

        var instructor = await _instructorService.Update(id, updateDto);
        if (instructor == null)
            return NotFound(new { mensaje = $"No existe el instructor con id {id}" });

        return Ok(instructor);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<InstructorDto>> Delete(int id)
    {
        if (!await _instructorService.ValidateDelete(id))
            return Conflict(new { errores = _instructorService.Errors });

        var instructor = await _instructorService.Delete(id);
        if (instructor == null)
            return NotFound(new { mensaje = $"No existe el instructor con id {id}" });

        return Ok(instructor);
    }
}
