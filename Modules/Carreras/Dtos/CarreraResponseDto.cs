namespace SistemaRegistroEstudiantes.Modules.Carreras.Dtos;

public class CarreraResponseDto
{
    public Guid Uuid { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
}