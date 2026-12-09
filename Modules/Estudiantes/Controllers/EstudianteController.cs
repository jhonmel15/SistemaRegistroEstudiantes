
using Microsoft.AspNetCore.Mvc;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Dtos;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Services;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Controllers;

[ApiController]
[Route("api/estudiantes")]
public class EstudianteController : ControllerBase
{
    private readonly EstudianteService _service;

    public EstudianteController(EstudianteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var estudiantes = await _service.ObtenerTodos();
        return Ok(estudiantes);
    }

    [HttpGet("por-edad")]
    public async Task<IActionResult> ObtenerPorEdad(int edad)
    {
    var estudiantes = await _service.ObtenerPorEdad(edad);

    if (estudiantes.Count == 0)
        return NotFound(new { Message = "No existen estudiantes con esa edad." });

    return Ok(estudiantes);
    }

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> ObtenerPorUuid(Guid uuid)
    {
        var estudiante = await _service.ObtenerPorUuid(uuid);

        if (estudiante is null)
            return NotFound(new { Message = "Estudiante no encontrado" });

        return Ok(estudiante);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(EstudianteCreateDto dto)
    {
        var (estudiante, error) = await _service.Crear(dto);

        if (error is not null)
            return BadRequest(new { Message = error });

        return CreatedAtAction(
            nameof(ObtenerPorUuid),
            new { uuid = estudiante!.Uuid },
            estudiante);
    }

    [HttpPatch("{uuid:guid}")]
    public async Task<IActionResult> ActualizarParcialmente(
        Guid uuid,
        EstudiantePatchDto dto)
    {
        var (estudiante, error) = await _service.Actualizar(uuid, dto);

        if (error is not null)
        {
            if (error.Contains("no encontrado", StringComparison.OrdinalIgnoreCase))
                return NotFound(new { Message = error });

            return BadRequest(new { Message = error });
        }

        return Ok(estudiante);
    }

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Eliminar(Guid uuid)
    {
        var eliminado = await _service.Eliminar(uuid);

        if (!eliminado)
            return NotFound(new { Message = "Estudiante no encontrado" });

        return Ok(new { Message = "Estudiante eliminado correctamente" });
    }
}
