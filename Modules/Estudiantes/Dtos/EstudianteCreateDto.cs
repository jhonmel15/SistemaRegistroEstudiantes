using System.ComponentModel.DataAnnotations;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Dtos;

public class EstudianteCreateDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
    public required string Nombre { get; set; }

    [Required(ErrorMessage = "El apellido es requerido")]
    [MaxLength(100, ErrorMessage = "El apellido no puede tener más de 100 caracteres")]
    public required string Apellido { get; set; }

    [Required(ErrorMessage = "La matrícula es requerida")]
    [MaxLength(30, ErrorMessage = "La matrícula no puede tener más de 30 caracteres")]
    public required string Matricula { get; set; }

    [Required(ErrorMessage = "La carrera es requerida")]
    [MaxLength(150, ErrorMessage = "La carrera no puede tener más de 150 caracteres")]
    public required string Carrera { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La edad debe ser mayor que cero")]
    public required int Edad { get; set; }
}