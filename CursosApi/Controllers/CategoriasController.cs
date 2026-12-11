using CursosApi.DTOs;
using CursosApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CursosApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController : ControllerBase
{
    private readonly ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto> _categoriaService;
    private readonly IValidator<CategoriaInsertDto> _insertValidator;
    private readonly IValidator<CategoriaUpdateDto> _updateValidator;

    public CategoriasController(
        [FromKeyedServices("categoriaService")] ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto> categoriaService,
        IValidator<CategoriaInsertDto> insertValidator,
        IValidator<CategoriaUpdateDto> updateValidator)
    {
        _categoriaService = categoriaService;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> Get() =>
        Ok(await _categoriaService.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var categoria = await _categoriaService.GetById(id);
        if (categoria == null)
            return NotFound(new { mensaje = $"No existe la categoría con id {id}" });

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Add(CategoriaInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _categoriaService.Validate(insertDto))
            return BadRequest(new { errores = _categoriaService.Errors });

        var categoria = await _categoriaService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = categoria.CategoriaId }, categoria);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> Update(int id, CategoriaUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _categoriaService.Validate(id, updateDto))
            return BadRequest(new { errores = _categoriaService.Errors });

        var categoria = await _categoriaService.Update(id, updateDto);
        if (categoria == null)
            return NotFound(new { mensaje = $"No existe la categoría con id {id}" });

        return Ok(categoria);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> Delete(int id)
    {
        if (!await _categoriaService.ValidateDelete(id))
            return Conflict(new { errores = _categoriaService.Errors });

        var categoria = await _categoriaService.Delete(id);
        if (categoria == null)
            return NotFound(new { mensaje = $"No existe la categoría con id {id}" });

        return Ok(categoria);
    }
}
