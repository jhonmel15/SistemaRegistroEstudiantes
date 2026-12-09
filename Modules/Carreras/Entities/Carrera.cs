using SistemaRegistroEstudiantes.Modules.Estudiantes.Entities;

namespace SistemaRegistroEstudiantes.Modules.Carreras.Entities;

public class Carrera
{
    public int Id { get; set; }

    public Guid Uuid { get; set; }

    public required string Nombre { get; set; }

    public required string Codigo { get; set; }

    public ICollection<Estudiante> Estudiantes { get; set; } = [];
}