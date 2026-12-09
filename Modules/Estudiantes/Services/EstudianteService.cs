
using SistemaRegistroEstudiantes.Modules.Estudiantes.Dtos;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Entities;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Repositories;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Services;

public class EstudianteService
{
    private readonly EstudianteRepository _repository;

    public EstudianteService(EstudianteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<EstudianteResponseDto>> ObtenerTodos()
    { 
     var estudiantes = await _repository.ObtenerTodos();
     return estudiantes.Select(ToResponseDto).ToList();
    }

    public async Task<EstudianteResponseDto?> ObtenerPorUuid(Guid uuid)
    {
     var estudiante = await _repository.ObtenerPorUuid(uuid);
     return estudiante is null ? null : ToResponseDto(estudiante);
    }

    public async Task<List<EstudianteResponseDto>> ObtenerPorEdad(int edad)
    {
     var estudiantes = await _repository.ObtenerPorEdad(edad);
     return estudiantes.Select(ToResponseDto).ToList();
    }
    
    public async Task<(EstudianteResponseDto? Estudiante, string? Error)> Crear(
        EstudianteCreateDto dto)
    {

        var matriculaExistente =
            await _repository.ObtenerPorMatricula(dto.Matricula);

        if (matriculaExistente is not null)
        {
            return (null, "Ya existe un estudiante con esa matrícula.");
        }

        var estudiante = new Estudiante
        {
            
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Matricula = dto.Matricula,
            Carrera = dto.Carrera,
            Edad = dto.Edad
        };

        await _repository.Crear(estudiante);

        return (ToResponseDto(estudiante), null);
    }

    public async Task<(EstudianteResponseDto? Estudiante, string? Error)> Actualizar(
    Guid uuid,
    EstudiantePatchDto dto)
{
    var estudiante = await _repository.ObtenerPorUuid(uuid);

    if (estudiante is null)
    {
        return (null, "Estudiante no encontrado.");
    }

    if (dto.Nombre is not null)
        estudiante.Nombre = dto.Nombre;

    if (dto.Apellido is not null)
        estudiante.Apellido = dto.Apellido;

    if (dto.Matricula is not null)
    {
        var matriculaExistente =
            await _repository.ObtenerPorMatricula(dto.Matricula);

        if (matriculaExistente is not null &&
            matriculaExistente.Uuid != uuid)
        {
            return (null, "La matrícula ya pertenece a otro estudiante.");
        }

        estudiante.Matricula = dto.Matricula;
    }

    if (dto.Carrera is not null)
        estudiante.Carrera = dto.Carrera;

    if (dto.Edad.HasValue)
        estudiante.Edad = dto.Edad.Value;

    await _repository.Actualizar(estudiante);

    return (ToResponseDto(estudiante), null);
}

    public async Task<bool> Eliminar(Guid uuid)
    {
        var estudiante = await _repository.ObtenerPorUuid(uuid);

        if (estudiante is null)
        {
            return false;
        }

        await _repository.Eliminar(estudiante);

        return true;
    }

    private static EstudianteResponseDto ToResponseDto(Estudiante estudiante)
    
    {
     return new EstudianteResponseDto
    {
        Uuid = estudiante.Uuid,
        Nombre = estudiante.Nombre,
        Apellido = estudiante.Apellido,
        Matricula = estudiante.Matricula,
        Carrera = estudiante.Carrera,
        Edad = estudiante.Edad
    };
    }

}
