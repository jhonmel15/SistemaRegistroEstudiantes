using System.ComponentModel.DataAnnotations;

namespace SistemaRegistroEstudiantes.Modules.Estudiantes.Dtos;

public class EstudiantePatchDto
{
    [MinLength(1, ErrorMessage = "El nombre no puede estar vacío")]
    [RegularExpression(@".*\S.*", ErrorMessage = "El nombre no puede estar vacío")]
    [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
    public string? Nombre { get; set; }

    [MinLength(1, ErrorMessage = "El apellido no puede estar vacío")]
    [RegularExpression(@".*\S.*", ErrorMessage = "El apellido no puede estar vacío")]
    [MaxLength(100, ErrorMessage = "El apellido no puede tener más de 100 caracteres")]
    public string? Apellido { get; set; }

    [MinLength(1, ErrorMessage = "La matrícula no puede estar vacía")]
    [RegularExpression(@".*\S.*", ErrorMessage = "La matrícula no puede estar vacía")]
    [MaxLength(30, ErrorMessage = "La matrícula no puede tener más de 30 caracteres")]
    public string? Matricula { get; set; }

    [MinLength(1, ErrorMessage = "La carrera no puede estar vacía")]
    [RegularExpression(@".*\S.*", ErrorMessage = "La carrera no puede estar vacía")]
    [MaxLength(150, ErrorMessage = "La carrera no puede tener más de 150 caracteres")]
    public string? Carrera { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La edad debe ser mayor que cero")]
    public int? Edad { get; set; }
}