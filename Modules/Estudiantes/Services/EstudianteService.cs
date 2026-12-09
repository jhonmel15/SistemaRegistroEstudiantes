using SistemaRegistroEstudiantes.Exceptions;
using SistemaRegistroEstudiantes.Modules.Carreras.Dtos;
using SistemaRegistroEstudiantes.Modules.Carreras.Repositories;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Dtos;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Entities;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Repositories;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Services;

public class EstudianteService
{
    private readonly EstudianteRepository _repository;
    private readonly CarreraRepository _carreraRepository;

    public EstudianteService(
        EstudianteRepository repository,
        CarreraRepository carreraRepository)
    {
        _repository = repository;
        _carreraRepository = carreraRepository;
    }

    public async Task<List<EstudianteResponseDto>> ObtenerTodos()
    {
        var estudiantes = await _repository.ObtenerTodos();
        return estudiantes.Select(ToResponseDto).ToList();
    }

    public async Task<EstudianteResponseDto> ObtenerPorUuid(Guid uuid)
    {
        var estudiante = await _repository.ObtenerPorUuid(uuid)
            ?? throw new NotFoundException("Estudiante no encontrado");

        return ToResponseDto(estudiante);
    }

    public async Task<List<EstudianteResponseDto>> ObtenerPorEdad(int edad)
    {
        var estudiantes = await _repository.ObtenerPorEdad(edad);

        if (estudiantes.Count == 0)
        {
            throw new NotFoundException("No existen estudiantes con esa edad.");
        }

        return estudiantes.Select(ToResponseDto).ToList();
    }

    public async Task<EstudianteResponseDto> Crear(EstudianteCreateDto dto)
    {
        var carrera = await _carreraRepository.ObtenerPorUuid(dto.CarreraUuid)
            ?? throw new NotFoundException("La carrera no existe");

        var matriculaExistente =
            await _repository.ObtenerPorMatricula(dto.Matricula);

        if (matriculaExistente is not null)
        {
            throw new ConflictException("Ya existe un estudiante con esa matrícula.");
        }

        var estudiante = new Estudiante
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Matricula = dto.Matricula,
            Edad = dto.Edad,
            Carrera = carrera
        };

        await _repository.Crear(estudiante);

        return ToResponseDto(estudiante);
    }

    public async Task<EstudianteResponseDto> Actualizar(
        Guid uuid,
        EstudiantePatchDto dto)
    {
        if (dto.Nombre is null &&
            dto.Apellido is null &&
            dto.Matricula is null &&
            dto.CarreraUuid is null &&
            dto.Edad is null)
        {
            throw new BadRequestException("Debe enviar al menos un campo para actualizar.");
        }

        var estudiante = await _repository.ObtenerPorUuid(uuid)
            ?? throw new NotFoundException("Estudiante no encontrado");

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
                throw new ConflictException("La matrícula ya pertenece a otro estudiante.");
            }

            estudiante.Matricula = dto.Matricula;
        }

        if (dto.CarreraUuid.HasValue)
        {
            var carrera = await _carreraRepository.ObtenerPorUuid(dto.CarreraUuid.Value)
                ?? throw new NotFoundException("La carrera no existe");

            estudiante.Carrera = carrera;
        }

        if (dto.Edad.HasValue)
            estudiante.Edad = dto.Edad.Value;

        await _repository.Actualizar();

        return ToResponseDto(estudiante);
    }

    public async Task Eliminar(Guid uuid)
    {
        var estudiante = await _repository.ObtenerPorUuid(uuid)
            ?? throw new NotFoundException("Estudiante no encontrado");

        await _repository.Eliminar(estudiante);
    }

    public static EstudianteResponseDto ToResponseDto(Estudiante estudiante)
    {
        return new EstudianteResponseDto
        {
            Uuid = estudiante.Uuid,
            Nombre = estudiante.Nombre,
            Apellido = estudiante.Apellido,
            Matricula = estudiante.Matricula,
            Edad = estudiante.Edad,
            Carrera = new CarreraResponseDto
            {
                Uuid = estudiante.Carrera.Uuid,
                Nombre = estudiante.Carrera.Nombre,
                Codigo = estudiante.Carrera.Codigo
            }
        };
    }
}