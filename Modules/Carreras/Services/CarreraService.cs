using SistemaRegistroEstudiantes.Exceptions;
using SistemaRegistroEstudiantes.Modules.Carreras.Dtos;
using SistemaRegistroEstudiantes.Modules.Carreras.Entities;
using SistemaRegistroEstudiantes.Modules.Carreras.Repositories;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Dtos;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Repositories;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Services;

namespace SistemaRegistroEstudiantes.Modules.Carreras.Services;

public class CarreraService
{
    private readonly CarreraRepository _repository;
    private readonly EstudianteRepository _estudianteRepository;

    public CarreraService(
        CarreraRepository repository,
        EstudianteRepository estudianteRepository)
    {
        _repository = repository;
        _estudianteRepository = estudianteRepository;
    }

    public async Task<List<CarreraResponseDto>> ObtenerTodas()
    {
        var carreras = await _repository.ObtenerTodas();
        return carreras.Select(ToResponseDto).ToList();
    }

    public async Task<CarreraResponseDto> ObtenerPorUuid(Guid uuid)
    {
        var carrera = await _repository.ObtenerPorUuid(uuid)
            ?? throw new NotFoundException("Carrera no encontrada");

        return ToResponseDto(carrera);
    }

    public async Task<List<EstudianteResponseDto>> ObtenerEstudiantes(Guid uuid)
    {
        var carrera = await _repository.ObtenerPorUuid(uuid)
            ?? throw new NotFoundException("Carrera no encontrada");

        var estudiantes = await _estudianteRepository.ObtenerPorCarrera(carrera.Id);

        return estudiantes.Select(EstudianteService.ToResponseDto).ToList();
    }

    public async Task<CarreraResponseDto> Crear(CarreraCreateDto dto)
    {
        var existente = await _repository.ObtenerPorCodigo(dto.Codigo);

        if (existente is not null)
        {
            throw new ConflictException("Ya existe una carrera con ese código.");
        }

        var carrera = new Carrera
        {
            Nombre = dto.Nombre,
            Codigo = dto.Codigo
        };

        await _repository.Crear(carrera);

        return ToResponseDto(carrera);
    }

    public async Task Eliminar(Guid uuid)
    {
        var carrera = await _repository.ObtenerPorUuid(uuid)
            ?? throw new NotFoundException("Carrera no encontrada");

        if (await _repository.TieneEstudiantes(carrera.Id))
        {
            throw new ConflictException(
                "No se puede eliminar la carrera porque tiene estudiantes asociados.");
        }

        await _repository.Eliminar(carrera);
    }

    private static CarreraResponseDto ToResponseDto(Carrera carrera)
    {
        return new CarreraResponseDto
        {
            Uuid = carrera.Uuid,
            Nombre = carrera.Nombre,
            Codigo = carrera.Codigo
        };
    }
}