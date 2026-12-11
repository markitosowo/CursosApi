using CursosApi.DTOs;
using CursosApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CursosApi.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class InscripcionesController : ControllerBase
{
    private readonly ICommonService<InscripcionDto, InscripcionInsertDto, InscripcionUpdateDto> _inscripcionService;
    private readonly IValidator<InscripcionInsertDto> _insertValidator;
    private readonly IValidator<InscripcionUpdateDto> _updateValidator;

    public InscripcionesController(
        [FromKeyedServices("inscripcionService")] ICommonService<InscripcionDto, InscripcionInsertDto, InscripcionUpdateDto> inscripcionService,
        IValidator<InscripcionInsertDto> insertValidator,
        IValidator<InscripcionUpdateDto> updateValidator)
    {
        _inscripcionService = inscripcionService;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InscripcionDto>>> Get() =>
        Ok(await _inscripcionService.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InscripcionDto>> GetById(int id)
    {
        var inscripcion = await _inscripcionService.GetById(id);
        if (inscripcion == null)
            return NotFound(new { mensaje = $"No existe la inscripción con id {id}" });

        return Ok(inscripcion);
    }

    [HttpPost]
    public async Task<ActionResult<InscripcionDto>> Add(InscripcionInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _inscripcionService.Validate(insertDto))
            return BadRequest(new { errores = _inscripcionService.Errors });

        var inscripcion = await _inscripcionService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = inscripcion.InscripcionId }, inscripcion);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<InscripcionDto>> Update(int id, InscripcionUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _inscripcionService.Validate(id, updateDto))
            return BadRequest(new { errores = _inscripcionService.Errors });

        var inscripcion = await _inscripcionService.Update(id, updateDto);
        if (inscripcion == null)
            return NotFound(new { mensaje = $"No existe la inscripción con id {id}" });

        return Ok(inscripcion);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<InscripcionDto>> Delete(int id)
    {
        if (!await _inscripcionService.ValidateDelete(id))
            return Conflict(new { errores = _inscripcionService.Errors });

        var inscripcion = await _inscripcionService.Delete(id);
        if (inscripcion == null)
            return NotFound(new { mensaje = $"No existe la inscripción con id {id}" });

        return Ok(inscripcion);
    }
}
