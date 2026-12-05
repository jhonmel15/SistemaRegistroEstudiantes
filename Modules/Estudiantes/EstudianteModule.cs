
using SistemaRegistroEstudiantes.Modules.Estudiantes.Repositories;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Services;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes;

public static class EstudianteModule
{
    public static IServiceCollection AddEstudianteModule(
        this IServiceCollection services)
    {
        services.AddScoped<EstudianteRepository>();
        services.AddScoped<EstudianteService>();

        return services;
    }
}
