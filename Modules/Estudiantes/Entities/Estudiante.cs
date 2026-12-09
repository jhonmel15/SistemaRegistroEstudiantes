namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Entities;

public class Estudiante
{
    public int Id { get; set; }

    public Guid Uuid { get; set; }

    public required string Nombre { get; set; }

    public required string Apellido { get; set; }

    public required string Matricula { get; set; }

    public required string Carrera { get; set; }

    public required int Edad { get; set; }
}
