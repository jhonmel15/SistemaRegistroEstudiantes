using SistemaRegistroEstudiantes.Modules.Carreras.Repositories;
using SistemaRegistroEstudiantes.Modules.Carreras.Services;

namespace SistemaRegistroEstudiantes.Modules.Carreras;

public static class CarreraModule
{
    public static IServiceCollection AddCarreraModule(
        this IServiceCollection services)
    {
        services.AddScoped<CarreraRepository>();
        services.AddScoped<CarreraService>();

        return services;
    }
}