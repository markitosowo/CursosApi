using CursosApi.DTOs;
using CursosApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CursosApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AlumnosController : ControllerBase
{
    private readonly ICommonService<AlumnoDto, AlumnoInsertDto, AlumnoUpdateDto> _alumnoService;
    private readonly IValidator<AlumnoInsertDto> _insertValidator;
    private readonly IValidator<AlumnoUpdateDto> _updateValidator;

    public AlumnosController(
        [FromKeyedServices("alumnoService")] ICommonService<AlumnoDto, AlumnoInsertDto, AlumnoUpdateDto> alumnoService,
        IValidator<AlumnoInsertDto> insertValidator,
        IValidator<AlumnoUpdateDto> updateValidator)
    {
        _alumnoService = alumnoService;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlumnoDto>>> Get() =>
        Ok(await _alumnoService.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlumnoDto>> GetById(int id)
    {
        var alumno = await _alumnoService.GetById(id);
        if (alumno == null)
            return NotFound(new { mensaje = $"No existe el alumno con id {id}" });

        return Ok(alumno);
    }

    [HttpPost]
    public async Task<ActionResult<AlumnoDto>> Add(AlumnoInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _alumnoService.Validate(insertDto))
            return BadRequest(new { errores = _alumnoService.Errors });

        var alumno = await _alumnoService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = alumno.AlumnoId }, alumno);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AlumnoDto>> Update(int id, AlumnoUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _alumnoService.Validate(id, updateDto))
            return BadRequest(new { errores = _alumnoService.Errors });

        var alumno = await _alumnoService.Update(id, updateDto);
        if (alumno == null)
            return NotFound(new { mensaje = $"No existe el alumno con id {id}" });

        return Ok(alumno);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<AlumnoDto>> Delete(int id)
    {
        if (!await _alumnoService.ValidateDelete(id))
            return Conflict(new { errores = _alumnoService.Errors });

        var alumno = await _alumnoService.Delete(id);
        if (alumno == null)
            return NotFound(new { mensaje = $"No existe el alumno con id {id}" });

        return Ok(alumno);
    }
}
