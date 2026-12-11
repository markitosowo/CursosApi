using System.Text.RegularExpressions;
using CursosApi.DTOs;
using CursosApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CursosApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CursosController : ControllerBase
{
    private readonly ICommonService<CursoDto, CursoInsertDto, CursoUpdateDto> _cursoService;
    private readonly ITipoCambioService _tipoCambioService;
    private readonly IValidator<CursoInsertDto> _insertValidator;
    private readonly IValidator<CursoUpdateDto> _updateValidator;

    public CursosController(
        [FromKeyedServices("cursoService")] ICommonService<CursoDto, CursoInsertDto, CursoUpdateDto> cursoService,
        ITipoCambioService tipoCambioService,
        IValidator<CursoInsertDto> insertValidator,
        IValidator<CursoUpdateDto> updateValidator)
    {
        _cursoService = cursoService;
        _tipoCambioService = tipoCambioService;
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CursoDto>>> Get() =>
        Ok(await _cursoService.Get());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CursoDto>> GetById(int id)
    {
        var curso = await _cursoService.GetById(id);
        if (curso == null)
            return NotFound(new { mensaje = $"No existe el curso con id {id}" });

        return Ok(curso);
    }

    [HttpGet("{id:int}/precio")]
    public async Task<ActionResult<PrecioConvertidoDto>> GetPrecio(int id, [FromQuery] string moneda = "USD")
    {
        if (!Regex.IsMatch(moneda, "^[A-Za-z]{3}$"))
            return BadRequest(new { errores = new[] { "La moneda debe ser un código de 3 letras, por ejemplo USD o EUR" } });

        var curso = await _cursoService.GetById(id);
        if (curso == null)
            return NotFound(new { mensaje = $"No existe el curso con id {id}" });

        var tipoCambio = await _tipoCambioService.ObtenerTipoCambio(moneda);
        if (tipoCambio == null)
            return BadRequest(new { errores = new[] { $"No se pudo obtener el tipo de cambio de MXN a {moneda.ToUpperInvariant()}" } });

        return Ok(new PrecioConvertidoDto
        {
            CursoId = curso.CursoId,
            Titulo = curso.Titulo,
            PrecioMxn = curso.Precio,
            Moneda = tipoCambio.MonedaDestino,
            TipoCambio = tipoCambio.Tasa,
            PrecioConvertido = Math.Round(curso.Precio * tipoCambio.Tasa, 2),
            FechaTipoCambio = tipoCambio.Fecha
        });
    }

    [HttpPost]
    public async Task<ActionResult<CursoDto>> Add(CursoInsertDto insertDto)
    {
        var validacion = await _insertValidator.ValidateAsync(insertDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _cursoService.Validate(insertDto))
            return BadRequest(new { errores = _cursoService.Errors });

        var curso = await _cursoService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = curso.CursoId }, curso);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CursoDto>> Update(int id, CursoUpdateDto updateDto)
    {
        var validacion = await _updateValidator.ValidateAsync(updateDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _cursoService.Validate(id, updateDto))
            return BadRequest(new { errores = _cursoService.Errors });

        var curso = await _cursoService.Update(id, updateDto);
        if (curso == null)
            return NotFound(new { mensaje = $"No existe el curso con id {id}" });

        return Ok(curso);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CursoDto>> Delete(int id)
    {
        if (!await _cursoService.ValidateDelete(id))
            return Conflict(new { errores = _cursoService.Errors });

        var curso = await _cursoService.Delete(id);
        if (curso == null)
            return NotFound(new { mensaje = $"No existe el curso con id {id}" });

        return Ok(curso);
    }
}
