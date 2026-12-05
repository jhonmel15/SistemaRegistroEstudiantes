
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

    public async Task<EstudianteResponseDto?> ObtenerPorId(Guid id)
    {
     var estudiante = await _repository.ObtenerPorId(id);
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
        if (string.IsNullOrWhiteSpace(dto.Nombre) ||
            string.IsNullOrWhiteSpace(dto.Apellido) ||
            string.IsNullOrWhiteSpace(dto.Matricula) ||
            string.IsNullOrWhiteSpace(dto.Carrera) ||
            dto.Edad <= 0)
        {
            return (null, "Todos los campos son obligatorios y la edad debe ser mayor que cero.");
        }

        var matriculaExistente =
            await _repository.ObtenerPorMatricula(dto.Matricula);

        if (matriculaExistente is not null)
        {
            return (null, "Ya existe un estudiante con esa matrícula.");
        }

        var estudiante = new Estudiante
        {
            Id = Guid.NewGuid(),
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
        Guid id,
        EstudiantePatchDto dto)
    {
        var estudiante = await _repository.ObtenerPorId(id);

        if (estudiante is null)
        {
            return (null, "Estudiante no encontrado.");
        }

        if (dto.Nombre is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return (null, "El nombre no puede estar vacío.");

            estudiante.Nombre = dto.Nombre;
        }

        if (dto.Apellido is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.Apellido))
                return (null, "El apellido no puede estar vacío.");

            estudiante.Apellido = dto.Apellido;
        }

        if (dto.Matricula is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.Matricula))
                return (null, "La matrícula no puede estar vacía.");

            var matriculaExistente =
                await _repository.ObtenerPorMatricula(dto.Matricula);

            if (matriculaExistente is not null &&
                matriculaExistente.Id != id)
            {
                return (null, "La matrícula ya pertenece a otro estudiante.");
            }

            estudiante.Matricula = dto.Matricula;
        }

        if (dto.Carrera is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.Carrera))
                return (null, "La carrera no puede estar vacía.");

            estudiante.Carrera = dto.Carrera;
        }

        if (dto.Edad.HasValue)
        {
            if (dto.Edad.Value <= 0)
                return (null, "La edad debe ser mayor que cero.");

            estudiante.Edad = dto.Edad.Value;
        }

        await _repository.Actualizar(estudiante);

        return (ToResponseDto(estudiante), null);
    }

    public async Task<bool> Eliminar(Guid id)
    {
        var estudiante = await _repository.ObtenerPorId(id);

        if (estudiante is null)
        {
            return false;
        }

        await _repository.Eliminar(estudiante);

        return true;
    }


    public async Task<(Estudiante? Estudiante, string? Error)> ActualizarCarrera(
        Guid id,
        string carrera)
    {
        var estudiante = await _repository.ObtenerPorId(id);

        if (estudiante is null)
        {
            return (null, "Estudiante no encontrado.");
        }

        if (string.IsNullOrWhiteSpace(carrera))
        {
            return (null, "La carrera es obligatoria.");
        }

        estudiante.Carrera = carrera;

        await _repository.Actualizar(estudiante);

        return (estudiante, null);
    }

    private static EstudianteResponseDto ToResponseDto(Estudiante estudiante)
    
    {
     return new EstudianteResponseDto
    {
        Id = estudiante.Id,
        Nombre = estudiante.Nombre,
        Apellido = estudiante.Apellido,
        Matricula = estudiante.Matricula,
        Carrera = estudiante.Carrera,
        Edad = estudiante.Edad
    };
    }

}
