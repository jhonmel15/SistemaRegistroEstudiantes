using SistemaRegistroEstudiantes.Modules.Carreras.Dtos;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Dtos;

public class EstudianteResponseDto
{
    public Guid Uuid { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public int Edad { get; set; }
    public CarreraResponseDto Carrera { get; set; } = new();
}