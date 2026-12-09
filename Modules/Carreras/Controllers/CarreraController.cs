using Microsoft.AspNetCore.Mvc;
using SistemaRegistroEstudiantes.Modules.Carreras.Dtos;
using SistemaRegistroEstudiantes.Modules.Carreras.Services;

namespace SistemaRegistroEstudiantes.Modules.Carreras.Controllers;

[ApiController]
[Route("api/carreras")]
public class CarreraController : ControllerBase
{
    private readonly CarreraService _service;

    public CarreraController(CarreraService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodas()
    {
        return Ok(await _service.ObtenerTodas());
    }

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> ObtenerPorUuid(Guid uuid)
    {
        return Ok(await _service.ObtenerPorUuid(uuid));
    }

    // Lado "muchos" de la relación: estudiantes de una carrera
    [HttpGet("{uuid:guid}/estudiantes")]
    public async Task<IActionResult> ObtenerEstudiantes(Guid uuid)
    {
        return Ok(await _service.ObtenerEstudiantes(uuid));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CarreraCreateDto dto)
    {
        var carrera = await _service.Crear(dto);

        return CreatedAtAction(
            nameof(ObtenerPorUuid),
            new { uuid = carrera.Uuid },
            carrera);
    }

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Eliminar(Guid uuid)
    {
        await _service.Eliminar(uuid);

        return Ok(new { Message = "Carrera eliminada correctamente" });
    }
}