using SistemaRegistroEstudiantes.Modules.Carreras.Entities;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Entities;

public class Estudiante
{
    public int Id { get; set; }

    public Guid Uuid { get; set; }

    public required string Nombre { get; set; }

    public required string Apellido { get; set; }

    public required string Matricula { get; set; }

    public required int Edad { get; set; }

    public int CarreraId { get; set; }

    public Carrera Carrera { get; set; } = null!;
}