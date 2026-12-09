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
        return Ok(await _service.ObtenerTodos());
    }

    [HttpGet("por-edad")]
    public async Task<IActionResult> ObtenerPorEdad(int edad)
    {
        return Ok(await _service.ObtenerPorEdad(edad));
    }

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> ObtenerPorUuid(Guid uuid)
    {
        return Ok(await _service.ObtenerPorUuid(uuid));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(EstudianteCreateDto dto)
    {
        var estudiante = await _service.Crear(dto);

        return CreatedAtAction(
            nameof(ObtenerPorUuid),
            new { uuid = estudiante.Uuid },
            estudiante);
    }

    [HttpPatch("{uuid:guid}")]
    public async Task<IActionResult> ActualizarParcialmente(
        Guid uuid,
        EstudiantePatchDto dto)
    {
        return Ok(await _service.Actualizar(uuid, dto));
    }

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Eliminar(Guid uuid)
    {
        await _service.Eliminar(uuid);

        return Ok(new { Message = "Estudiante eliminado correctamente" });
    }
}